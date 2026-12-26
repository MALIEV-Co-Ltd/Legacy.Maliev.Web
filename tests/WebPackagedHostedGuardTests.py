"""Offline guards; no image, SDK, provider, or container processes are started."""
import importlib.util
import fnmatch
from pathlib import Path
import sys
import subprocess
import tempfile
import unittest
from unittest.mock import patch

sys.dont_write_bytecode = True
path = Path(__file__).resolve().parents[1] / 'scripts/run-web-packaged-hosted.py'
spec = importlib.util.spec_from_file_location('packaged', path)
packaged = importlib.util.module_from_spec(spec)
spec.loader.exec_module(packaged)


class Guards(unittest.TestCase):
    def environment(self):
        return {'GITHUB_ACTIONS': 'true', 'RUNNER_ENVIRONMENT': 'github-hosted',
                'WEB_HEAD': 'a' * 40, 'GITHUB_REPOSITORY': packaged.REPOSITORY}

    def test_local_and_self_hosted_refused(self):
        for environment in ({}, dict(self.environment(), RUNNER_ENVIRONMENT='self-hosted')):
            with self.assertRaises(ValueError):
                packaged.require_hosted(environment)

    def test_non_web_and_unpinned_refused(self):
        for environment in (dict(self.environment(), WEB_HEAD='main'),
                            dict(self.environment(), GITHUB_REPOSITORY='other/repository')):
            with self.assertRaises(ValueError):
                packaged.require_hosted(environment)

    def test_owned_hosted_identity_accepted(self):
        self.assertEqual(packaged.require_hosted(self.environment()), 'a' * 40)

    def test_modified_producer_script_refused(self):
        with self.assertRaises(ValueError):
            packaged.producer_gate({'sha': packaged.PRODUCER_BLOB, 'content': 'cHJpbnQoMSk='})

    def test_caller_joins_exact_producer_with_validation_read_permission_and_deploy_guard(self):
        import yaml
        caller = yaml.safe_load((path.parents[1] / '.github/workflows/publish-image.yml').read_text())
        job = caller['jobs']['publish']
        self.assertEqual(job['uses'], 'MALIEV-Co-Ltd/Legacy.Maliev.Workflows/'
                         '.github/workflows/publish-image.yml@' + packaged.PRODUCER)
        self.assertEqual(job['permissions']['actions'], 'read')
        self.assertEqual(job['permissions']['contents'], 'read')
        self.assertEqual(job['permissions']['id-token'], 'write')
        self.assertEqual(job['if'], "vars.LEGACY_DEPLOY_ENABLED == 'true'")

    def test_fx_graph_change_requires_fresh_actual_image_proof(self):
        import yaml
        workflow = yaml.safe_load((path.parents[1] / '.github/workflows/web-packaged-image.yml').read_text())
        events = workflow.get('on', workflow.get(True))
        self.assertIn('tests/fx-joined/candidate-graph.json', events['pull_request']['paths'])

    def test_packaged_dist_changes_require_fresh_actual_image_proof(self):
        import yaml
        workflow = yaml.safe_load((path.parents[1] / '.github/workflows/web-packaged-image.yml').read_text())
        events = workflow.get('on', workflow.get(True))
        patterns = events['pull_request']['paths']
        self.assertIn('Legacy.Maliev.Web/wwwroot/dist/**', patterns)
        viewer = 'Legacy.Maliev.Web/wwwroot/dist/instant-quotation-viewer.mjs'
        self.assertTrue((path.parents[1] / viewer).is_file())
        self.assertTrue(any(fnmatch.fnmatchcase(viewer, pattern) for pattern in patterns))

    def test_reviewed_candidate_asset_witness_requires_fresh_actual_image_proof(self):
        import yaml
        workflow = yaml.safe_load((path.parents[1] / '.github/workflows/web-packaged-image.yml').read_text())
        events = workflow.get('on', workflow.get(True))
        patterns = events['pull_request']['paths']
        self.assertIn('tests/fx-joined/reviewed-candidate-*-assets.json', patterns)
        fixture = 'tests/fx-joined/reviewed-candidate-printing758-assets.json'
        self.assertTrue((path.parents[1] / fixture).is_file())
        self.assertTrue(any(fnmatch.fnmatchcase(fixture, pattern) for pattern in patterns))

    def test_each_post_publish_failure_requires_its_own_validator_diagnostic(self):
        for name, reason in [('manifest', 'invalid-manifest'), ('short-font', 'invalid-woff2-header'),
                             ('empty-script', 'missing-or-empty-asset')]:
            with self.subTest(name=name):
                diagnostic = '#31 0.091 [release-assets] FAILED: ' + reason + '\n'
                rejection = packaged.require_rejection(name, 1, diagnostic, False)
                self.assertEqual(reason, rejection['validatorError'])
                self.assertFalse(rejection['imageProduced'])
                for status, text, created in ((1, 'network error', False), (0, diagnostic, False),
                                              (1, diagnostic, True), (1, diagnostic * 2, False),
                                              (1, diagnostic.replace(reason, 'inspection-incomplete'), False)):
                    with self.assertRaises(ValueError):
                        packaged.require_rejection(name, status, text, created)

    def test_post_publish_faults_use_private_filesystem_exports_without_an_image(self):
        with tempfile.TemporaryDirectory() as root:
            output = Path(root) / 'evidence'
            output.mkdir()
            for spill in ('none', 'tar', 'metadata'):
                with self.subTest(spill=spill):
                    cases = iter(packaged.PUBLISH_FAULTS)

                    def build(argv, *, input, stdout, **kwargs):
                        name = next(cases)
                        self.assertEqual(argv[:2], ['docker', 'build'])
                        self.assertNotIn('--iidfile', argv)
                        self.assertNotIn('--tag', argv)
                        self.assertNotIn('--load', argv)
                        self.assertNotIn('--push', argv)
                        dest = argv[argv.index('--output') + 1]
                        self.assertTrue(dest.startswith('type=tar,dest='))
                        archive = Path(dest.removeprefix('type=tar,dest='))
                        metadata = Path(argv[argv.index('--metadata-file') + 1])
                        self.assertEqual(archive.parent.parent, location.parent)
                        self.assertEqual(metadata.parent, archive.parent)
                        self.assertIn(packaged.PUBLISH_FAULTS[name][0], input)
                        # Buildx can create a zero-length destination before the solve.
                        archive.write_bytes(b'leak' if spill == 'tar' else b'')
                        if spill == 'metadata':
                            metadata.write_text('{}')
                        stdout.write('#12 0.01 [release-assets] FAILED: ' +
                                     packaged.PUBLISH_FAULTS[name][2] + '\n')
                        return subprocess.CompletedProcess(argv, 1)

                    proof = {}
                    with patch.object(packaged.subprocess, 'run', side_effect=build):
                        location = output / spill
                        location.mkdir()
                        if spill == 'none':
                            packaged.check_published_faults(location, proof)
                            self.assertEqual(set(proof['rejections']), set(packaged.PUBLISH_FAULTS))
                        else:
                            with self.assertRaisesRegex(ValueError, 'no-image rejection'):
                                packaged.check_published_faults(location, proof)
                    self.assertTrue(all(p.name in ('none', 'tar', 'metadata') for p in output.iterdir()))

    def test_damaged_inputs_only_change_the_completed_publish_payload(self):
        source = (path.parents[1] / packaged.DOCKERFILE).read_text()
        for fault in packaged.PUBLISH_FAULTS:
            damaged = packaged.damaged_dockerfile(source, fault)
            self.assertLess(damaged.index('RUN dotnet publish'), damaged.index('set -- /app/wwwroot/dist/'))
            self.assertLess(damaged.index('set -- /app/wwwroot/dist/'), damaged.index(' AS verified'))
            self.assertEqual(source, ''.join(line for line in damaged.splitlines(keepends=True)
                                              if 'set -- /app/wwwroot/dist/' not in line))

    def test_release_validator_changes_require_fresh_actual_image_proof(self):
        import yaml
        events = yaml.safe_load((path.parents[1] / '.github/workflows/web-packaged-image.yml').read_text())[True]
        self.assertIn('Legacy.Maliev.Web/verify-release-assets.mjs', events['pull_request']['paths'])

    def test_scratch_missing_revision_and_not_applicable_receipts_refused(self):
        for receipt in ({}, {'status': 'not-applicable'},
                        {'status': 'accepted', 'sourceRevision': 'b' * 40}):
            with self.assertRaises(ValueError):
                packaged.accepted_receipt(receipt, 'a' * 40)

    def test_corpus_and_immutable_image_required(self):
        receipt = {'status': 'accepted', 'sourceRevision': 'a' * 40,
                   'assetCount': 25, 'fontCount': 12, 'imageId': 'sha256:' + 'b' * 64}
        self.assertEqual(packaged.accepted_receipt(receipt, 'a' * 40), receipt)
        for override in ({'assetCount': 21}, {'assetCount': 22}, {'assetCount': 24}, {'assetCount': 26},
                         {'fontCount': 0}, {'imageId': 'mutable-tag'}):
            with self.assertRaises(ValueError):
                packaged.accepted_receipt(dict(receipt, **override), 'a' * 40)


if __name__ == '__main__':
    unittest.main()
