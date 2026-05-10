FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["KafkaTest.Producer/KafkaTest.Producer.csproj", "KafkaTest.Producer/"]
COPY ["KafkaTest.Shared/KafkaTest.Shared.csproj", "KafkaTest.Shared/"]
RUN dotnet restore "KafkaTest.Producer/KafkaTest.Producer.csproj"
COPY . .
WORKDIR "/src/KafkaTest.Producer"
RUN dotnet build "./KafkaTest.Producer.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./KafkaTest.Producer.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "KafkaTest.Producer.dll"]
