# 构建上下文：仓库根目录
# docker build -f src/Services/NXAI.Agent.Host/Dockerfile -t nxai-agent:local .
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY Directory.Build.props Directory.Packages.props NXAI.sln ./
COPY src/ ./src/

RUN dotnet restore "src/Services/NXAI.Agent.Host/NXAI.Agent.Host.csproj"
RUN dotnet publish "src/Services/NXAI.Agent.Host/NXAI.Agent.Host.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "NXAI.Agent.Host.dll"]
