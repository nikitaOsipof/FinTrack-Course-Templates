# Эталонные файлы конфигурации публикации и контейнеризации FinTrack CLI

Данные файлы соответствуют настройкам, которые автоматически генерирует Visual Studio при выполнении заданий итогового зачета.

## 1. `FinTrack/Dockerfile` (Многоэтапная сборка Linux-контейнера)

```dockerfile
# Этап 1: Базовый образ среды выполнения .NET 8.0 (Linux)
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
WORKDIR /app

# Этап 2: Сборка проекта из исходного кода
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["FinTrack/FinTrack.csproj", "FinTrack/"]
RUN dotnet restore "./FinTrack/FinTrack.csproj"
COPY . .
WORKDIR "/src/FinTrack"
RUN dotnet build "./FinTrack.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Этап 3: Публикация релизных артефактов
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./FinTrack.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Этап 4: Финальный легковесный образ для запуска
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FinTrack.dll"]
```

## 2. `FinTrack/Properties/PublishProfiles/FD_SingleFile.pubxml` (Framework-Dependent Single-File)

```xml
<?xml version="1.0" encoding="utf-8"?>
<Project>
  <PropertyGroup>
    <Configuration>Release</Configuration>
    <Platform>Any CPU</Platform>
    <PublishDir>bin\Release\net8.0\publish\FD_SingleFile\</PublishDir>
    <PublishProtocol>FileSystem</PublishProtocol>
    <_TargetId>Folder</_TargetId>
    <TargetFramework>net8.0</TargetFramework>
    <RuntimeIdentifier>win-x64</RuntimeIdentifier>
    <SelfContained>false</SelfContained>
    <PublishSingleFile>true</PublishSingleFile>
    <PublishReadyToRun>false</PublishReadyToRun>
  </PropertyGroup>
</Project>
```

## 3. `FinTrack/Properties/PublishProfiles/SC_SingleFile.pubxml` (Self-Contained Single-File)

> **Примечание по `<PublishTrimmed>`:** для корректной работы полиморфной JSON-сериализации (`[JsonPolymorphic]`) через рефлексию параметр усечения кода оставлен в значении `false`.

```xml
<?xml version="1.0" encoding="utf-8"?>
<Project>
  <PropertyGroup>
    <Configuration>Release</Configuration>
    <Platform>Any CPU</Platform>
    <PublishDir>bin\Release\net8.0\publish\SC_SingleFile\</PublishDir>
    <PublishProtocol>FileSystem</PublishProtocol>
    <_TargetId>Folder</_TargetId>
    <TargetFramework>net8.0</TargetFramework>
    <RuntimeIdentifier>win-x64</RuntimeIdentifier>
    <SelfContained>true</SelfContained>
    <PublishSingleFile>true</PublishSingleFile>
    <PublishReadyToRun>true</PublishReadyToRun>
    <PublishTrimmed>false</PublishTrimmed>
  </PropertyGroup>
</Project>
```
