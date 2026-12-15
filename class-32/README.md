# Class-32: Docker (Getting Started)

This is the entry point to the Docker topic: a fresh, minimal ASP.NET Core Web API project named **`docker`** that serves as the sample application to containerize.

## About this snapshot

The project in this folder is the **default ASP.NET Core Web API template**, unchanged:

- `Program.cs` — minimal hosting with `AddOpenApi()` (mapped in Development only), `UseHttpsRedirection()`, and a single `GET /weatherforecast` endpoint returning 5 days of random forecasts (`WeatherForecast` record below it).
- `docker.csproj` — `net10.0`, `Microsoft.AspNetCore.OpenApi` 10.0.12.
- `docker.http` — ready-made `GET /weatherforecast/` request.
- `Properties/launchSettings.json` — `http` profile on `http://localhost:5298`, `https` profile on `https://localhost:7091`.

**No `Dockerfile` or `docker-compose.yml` exists in the Class-32 material**, so this branch intentionally commits the app exactly as created — the containerization layer (Dockerfile, `.dockerignore`, `docker build/run`, compose) is the natural next step to add on top of this branch, rather than being reconstructed here after the fact.

## How to run

```bash
# Run locally (no Docker needed):
cd class-32
dotnet run            # http://localhost:5298

# Then send the request in docker.http, or:
curl http://localhost:5298/weatherforecast
```
