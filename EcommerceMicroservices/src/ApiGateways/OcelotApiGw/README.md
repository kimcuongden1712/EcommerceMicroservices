# Ocelot API gateway

Ocelot routes the public Product catalog API and the existing Identity permission endpoints. Its Swagger aggregation UI includes those two APIs. The gateway also applies configured CORS and authentication middleware and uses Polly and cache integrations.

## Infrastructure and configuration

`HostExtensions` loads `ocelot.{Environment}.json`; the Development and Production launch profiles use their matching files, while Compose sets `ASPNETCORE_ENVIRONMENT=Local` and uses `ocelot.Local.json`. The root `ocelot.json` contains the four Product catalog routes but is not loaded by that configuration path. `ApiConfiguration` holds gateway, identity, and issuer URLs; `ElasticConfiguration:Uri` optionally enables Elasticsearch logging. Compose starts the identity service as `identity.api` with the container name `tedu.identity.api`.

Compose publishes gateway port **6020** and sets `ASPNETCORE_ENVIRONMENT=Local`; the local launch profile uses **5020**. Review the active Ocelot route file whenever downstream ports or service names change.

Run from the repository root with `dotnet run --project src/ApiGateways/OcelotApiGw/OcelotApiGw.csproj --launch-profile OcelotApiGw`.

## Docker hub

- docker login: docker login
- Go to docker hub, create a new repository: tedu-microservice-apigw-ocelot
- At root folder:
  - replace `kietphamdev` with your repo id
  - `docker build -t kietphamdev/tedu-microservice-apigw-ocelot -f src/ApiGateways/OcelotApiGw/Dockerfile src/.`
  - `docker push kietphamdev/tedu-microservice-apigw-ocelot`
