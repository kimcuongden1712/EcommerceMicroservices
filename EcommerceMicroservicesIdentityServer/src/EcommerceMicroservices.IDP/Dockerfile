FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 80
EXPOSE 443

# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["EcommerceMicroservices.IDP/EcommerceMicroservices.IDP.csproj", "EcommerceMicroservices.IDP/"]
COPY ["EcommerceMicroservices.IDP.Infrastructure/EcommerceMicroservices.IDP.Infrastructure.csproj", "EcommerceMicroservices.IDP.Infrastructure/"]
COPY ["EcommerceMicroservices.IDP.Presentation/EcommerceMicroservices.IDP.Presentation.csproj", "EcommerceMicroservices.IDP.Presentation/"]
RUN dotnet restore "EcommerceMicroservices.IDP/EcommerceMicroservices.IDP.csproj"
COPY . .
WORKDIR "/src/EcommerceMicroservices.IDP"
RUN dotnet build "EcommerceMicroservices.IDP.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "EcommerceMicroservices.IDP.csproj" -c $BUILD_CONFIGURATION -o /app/publish

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EcommerceMicroservices.IDP.dll"]