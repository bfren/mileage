# syntax=docker/dockerfile:1

# The .NET SDK, which global.json pins to 11: the app itself targets net10.0, so it runs on the net10 image below.
ARG DOTNET_VERSION=11.0

FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION}-alpine AS build
WORKDIR /src
COPY . .
ARG TARGETARCH
# The image is public, so the build fails if .dockerignore ever lets a config file through (#369).
RUN case "${TARGETARCH}" in \
        amd64) rid=linux-musl-x64 ;; \
        arm64) rid=linux-musl-arm64 ;; \
        *) echo "Unsupported architecture: ${TARGETARCH}" >&2; exit 1 ;; \
    esac \
    && dotnet publish apps/WebApp/WebApp.csproj \
        --configuration Release \
        --framework net10.0 \
        --runtime "${rid}" \
        --output /out \
        --no-self-contained \
    && configs="$(find /out -name 'jeebsconfig*.json')" \
    && if [ -n "${configs}" ]; then echo "Config files in the output: ${configs}" >&2; exit 1; fi

FROM bfren/aspnet:net10

COPY --from=build /out /app/live

ENV BF_ASPNET_ASSEMBLY="Mileage.WebApp.dll" \
	ASPNETCORE_ENVIRONMENT="Production"
