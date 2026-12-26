using System.Reflection;

namespace Legacy.Maliev.Web.Tests;

public sealed class LegacyServiceDefaultsIdentityContractTests
{
    // The joined financial proof is deliberately a frozen, independently pinned graph.
    private const string JoinedProofServiceDefaultsCommit = "c9f21151639f1911c780f2084dd2d757b4fb3e73";

    private const string RuntimeServiceDefaultsCommit = "abfd1a32cd6b4e96cd7657eb662d90f0d3dd9de0";

    private const string RuntimeContractsCommit = "fe17b8cea8ace3eef5434f8b29c9038f5c975613";

    private const string SharedWebPackageVersion = "10.0.14";
    private const string EfPackageVersion = "10.0.15";

    [Fact]
    public void WebProject_UsesLegacyServiceDefaultsOnly()
    {
        var root = FindRepositoryRoot();
        var project = File.ReadAllText(Path.Combine(root, "Legacy.Maliev.Web", "Legacy.Maliev.Web.csproj"));

        Assert.Contains("Legacy.Maliev.ServiceDefaults\\src\\Legacy.Maliev.ServiceDefaults\\Legacy.Maliev.ServiceDefaults.csproj", project, StringComparison.Ordinal);
        Assert.DoesNotContain("Maliev.Aspire\\Maliev.Aspire.ServiceDefaults", project, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Maliev.MessagingContracts", project, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("SharedLibraryVersion", project, StringComparison.Ordinal);
        Assert.DoesNotContain("PackageReference Include=\"Legacy.Maliev.ServiceDefaults\"", project, StringComparison.Ordinal);
        var infrastructure = File.ReadAllText(Path.Combine(root, "Legacy.Maliev.Web.Infrastructure", "Legacy.Maliev.Web.Infrastructure.csproj"));
        Assert.Contains("Legacy.Maliev.ServiceDefaults\\src\\Legacy.Maliev.ServiceDefaults\\Legacy.Maliev.ServiceDefaults.csproj", infrastructure, StringComparison.Ordinal);
        Assert.DoesNotContain("PackageReference Include=\"Legacy.Maliev.ServiceDefaults\"", infrastructure, StringComparison.Ordinal);
        var defaults = typeof(Microsoft.Extensions.Hosting.PrivateFailureObservationExtensions).Assembly;
        Assert.Equal("Legacy.Maliev.ServiceDefaults", defaults.GetName().Name);
        var version = defaults.GetCustomAttribute<AssemblyInformationalVersionAttribute>();
        Assert.NotNull(version);
        Assert.EndsWith($"+{RuntimeServiceDefaultsCommit}", version.InformationalVersion, StringComparison.Ordinal);
    }

    [Fact]
    public void WebDockerfile_ClonesOnlyLegacySharedDependencies()
    {
        var root = FindRepositoryRoot();
        var dockerfile = File.ReadAllText(Path.Combine(root, "Legacy.Maliev.Web", "Dockerfile"));

        Assert.Contains("github.com/MALIEV-Co-Ltd/Legacy.Maliev.ServiceDefaults.git", dockerfile, StringComparison.Ordinal);
        Assert.Contains("/dependencies/Legacy.Maliev.ServiceDefaults", dockerfile, StringComparison.Ordinal);
        Assert.Contains($"checkout {RuntimeServiceDefaultsCommit}", dockerfile, StringComparison.Ordinal);
        Assert.Contains("github.com/MALIEV-Co-Ltd/Legacy.Maliev.CompatibilityContracts.git", dockerfile, StringComparison.Ordinal);
        Assert.Contains("/dependencies/Legacy.Maliev.CompatibilityContracts", dockerfile, StringComparison.Ordinal);
        Assert.Contains($"checkout {RuntimeContractsCommit}", dockerfile, StringComparison.Ordinal);
        Assert.DoesNotContain("Maliev.Aspire", dockerfile, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Maliev.MessagingContracts", dockerfile, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void WebBuildWorkflow_UsesLegacySharedDependencies()
    {
        var root = FindRepositoryRoot();
        foreach (var name in new[] { "_build-and-test.yml", "billing-persistence.yml", "member-company-catalog-persistence.yml", "shipping-persistence.yml" })
        {
            var workflow = File.ReadAllText(Path.Combine(root, ".github", "workflows", name)).ReplaceLineEndings("\n");
            Assert.Contains("repository: MALIEV-Co-Ltd/Legacy.Maliev.ServiceDefaults\n" +
                $"          ref: {RuntimeServiceDefaultsCommit}\n" +
                "          path: .dependencies/Legacy.Maliev.ServiceDefaults", workflow, StringComparison.Ordinal);
            Assert.Contains("repository: MALIEV-Co-Ltd/Legacy.Maliev.CompatibilityContracts\n" +
                $"          ref: {RuntimeContractsCommit}\n" +
                "          path: .dependencies/Legacy.Maliev.CompatibilityContracts", workflow, StringComparison.Ordinal);
            Assert.DoesNotContain("MALIEV-Co-Ltd/Maliev.Aspire", workflow, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("MALIEV-Co-Ltd/Maliev.MessagingContracts", workflow, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public void WebProjects_RetainApprovedDirectFrameworkPackageVersions()
    {
        var root = FindRepositoryRoot();
        var webProject = File.ReadAllText(Path.Combine(root, "Legacy.Maliev.Web", "Legacy.Maliev.Web.csproj"));
        var testProject = File.ReadAllText(Path.Combine(root, "Legacy.Maliev.Web.Tests", "Legacy.Maliev.Web.Tests.csproj"));

        foreach (var package in new[]
        {
            "Microsoft.AspNetCore.Authentication.JwtBearer",
            "Microsoft.AspNetCore.OpenApi",
            "Microsoft.Extensions.Caching.StackExchangeRedis",
        })
        {
            Assert.Contains($"Include=\"{package}\" Version=\"{SharedWebPackageVersion}\"", webProject, StringComparison.Ordinal);
        }

        // Web aligns the EF runtime and EF health check with its explicit servicing patch.
        foreach (var package in new[]
        {
            "Microsoft.EntityFrameworkCore",
            "Microsoft.EntityFrameworkCore.Relational",
            "Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore",
        })
        {
            Assert.Contains($"Include=\"{package}\" Version=\"{EfPackageVersion}\"", webProject, StringComparison.Ordinal);
        }

        // Issue #572: only the owning DataProtection package uses the reviewed security servicing patch.
        Assert.Contains("Include=\"Microsoft.AspNetCore.DataProtection.StackExchangeRedis\" Version=\"10.0.13\"", webProject, StringComparison.Ordinal);

        Assert.Contains("Include=\"Microsoft.AspNetCore.Mvc.Testing\" Version=\"11.0.0\"", testProject, StringComparison.Ordinal);
        Assert.Contains("Include=\"MassTransit.RabbitMQ\" Version=\"9.2.5\"", webProject, StringComparison.Ordinal);
        Assert.Contains("Include=\"MassTransit.Abstractions\" Version=\"9.2.5\"", webProject, StringComparison.Ordinal);
        Assert.Contains("Include=\"Scalar.AspNetCore\" Version=\"2.19.0\"", webProject, StringComparison.Ordinal);
        Assert.DoesNotMatch("Microsoft\\.[^\"]+\" Version=\"10\\.0\\.(?:[0-9]|1[01])\"", webProject + testProject);
    }

    [Fact]
    public void JoinedWebGraph_UsesTheSameSelectedDefaultsWithoutChangingContracts()
    {
        var root = FindRepositoryRoot();
        using var graph = System.Text.Json.JsonDocument.Parse(File.ReadAllText(
            Path.Combine(root, "tests", "fx-joined", "candidate-graph.json")));
        Assert.Equal(JoinedProofServiceDefaultsCommit, graph.RootElement.GetProperty("webDefaultsCommit").GetString());
        Assert.Equal("78e48ffc4ee000df0510cba5e7c7a3c4c4d539d7",
            graph.RootElement.GetProperty("contractsCommit").GetString());
        var workflow = File.ReadAllText(Path.Combine(root, ".github", "workflows", "fx-joined.yml"));
        Assert.Contains($"ref: {JoinedProofServiceDefaultsCommit}\n          path: .dependencies/Legacy.Maliev.ServiceDefaults",
            workflow.Replace("\r\n", "\n", StringComparison.Ordinal), StringComparison.Ordinal);
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Legacy.Maliev.Web.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new DirectoryNotFoundException("Repository root was not found.");
    }
}
