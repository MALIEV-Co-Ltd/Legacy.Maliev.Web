# syntax=docker/dockerfile:1.7
FROM mcr.microsoft.com/dotnet/sdk:11.0-alpine AS build
WORKDIR /src
RUN apk add --no-cache git \
    && git clone --filter=blob:none --no-checkout https://github.com/MALIEV-Co-Ltd/Legacy.Maliev.ServiceDefaults.git /dependencies/Legacy.Maliev.ServiceDefaults \
    && git -C /dependencies/Legacy.Maliev.ServiceDefaults checkout abfd1a32cd6b4e96cd7657eb662d90f0d3dd9de0 \
    && git clone --filter=blob:none --no-checkout https://github.com/MALIEV-Co-Ltd/Legacy.Maliev.CompatibilityContracts.git /dependencies/Legacy.Maliev.CompatibilityContracts \
    && git -C /dependencies/Legacy.Maliev.CompatibilityContracts checkout fe17b8cea8ace3eef5434f8b29c9038f5c975613
COPY nuget.config Directory.Build.props ./
COPY Legacy.Maliev.Web.Application/Legacy.Maliev.Web.Application.csproj Legacy.Maliev.Web.Application/
COPY Legacy.Maliev.Web.Infrastructure/Legacy.Maliev.Web.Infrastructure.csproj Legacy.Maliev.Web.Infrastructure/
COPY Legacy.Maliev.Web/Legacy.Maliev.Web.csproj Legacy.Maliev.Web/
RUN dotnet restore Legacy.Maliev.Web/Legacy.Maliev.Web.csproj \
    -p:MalievWorkspaceRoot=/dependencies \
    -p:UseLocalMalievDependencies=true
COPY . .
RUN dotnet publish Legacy.Maliev.Web/Legacy.Maliev.Web.csproj \
    --configuration Release --no-restore --output /app /p:UseAppHost=false \
    -p:MalievWorkspaceRoot=/dependencies \
    -p:UseLocalMalievDependencies=true

# Pull only the runtime files needed by the asset validator. Do not run the
# source image, its package manager or its shell in the build or final image.
FROM --platform=$BUILDPLATFORM docker.io/library/node:24.24.0-alpine3.25@sha256:deb5d6677935319519001805859a80efb24b45a7e9e291f574809f3b938eba6f AS node-source
FROM --platform=$BUILDPLATFORM scratch AS verified
COPY --from=node-source /lib/ld-musl-*.so.1 /lib/
COPY --from=node-source /usr/lib/libgcc_s.so.1 /usr/lib/
COPY --from=node-source /usr/lib/libstdc++.so.6.0.34 /usr/lib/libstdc++.so.6
COPY --from=node-source /usr/local/bin/node /usr/local/bin/node
COPY --from=build /app/ /app/
USER 65532:65532
RUN --network=none --mount=type=bind,source=Legacy.Maliev.Web/verify-release-assets.mjs,target=/app/verify-release-assets.mjs,readonly \
    ["/usr/local/bin/node", "/app/verify-release-assets.mjs"]

FROM mcr.microsoft.com/dotnet/aspnet:11.0-alpine AS runtime
WORKDIR /app
RUN apk add --no-cache icu-data-full icu-libs
COPY --from=verified --chown=$APP_UID:$APP_UID /app .
RUN --network=none test ! -e /app/verify-release-assets.mjs && test ! -e /usr/local/bin/node
USER $APP_UID
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false
ENTRYPOINT ["dotnet", "Legacy.Maliev.Web.dll"]
