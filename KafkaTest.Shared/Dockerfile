FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["KafkaTest.Shared/KafkaTest.Shared.csproj", "KafkaTest.Shared/"]
RUN dotnet restore "KafkaTest.Shared/KafkaTest.Shared.csproj"
COPY . .
WORKDIR "/src/KafkaTest.Shared"
RUN dotnet build "./KafkaTest.Shared.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./KafkaTest.Shared.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "KafkaTest.Shared.dll"]
