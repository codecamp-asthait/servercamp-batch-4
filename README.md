# Class-32: Docker (Getting Started)

First Docker-oriented class: a minimal ASP.NET Core app (`docker`) is prepared as the project to containerize.

> **Note on this snapshot:** the class material saved for this branch is the starter project only — no `Dockerfile` or `docker-compose` file was part of the class folder, so none is committed here. The README documents the project exactly as it exists; containerization steps can be added on top of this branch later.

See [class-32/README.md](./class-32/README.md) for details.

## Project

| Project | What it is |
| --- | --- |
| `class-32/` (this folder is the project) | Default ASP.NET Core Web API template: `GET /weatherforecast` returning a 5-day forecast, OpenAPI in Development. This is the app intended to be Dockerized next. |

## How to run

```bash
# Locally, without Docker:
cd class-32
dotnet run            # http://localhost:5298  (http profile) — see docker.http
```
