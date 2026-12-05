# Text Scanner

[Русский](README.md) · **English**

A .NET 8 coursework application for analyzing text files. The REST API can upload a file, count its words, paragraphs, and characters, download the source, or generate a word cloud.

## Run

Install Docker Compose and start the [service configuration](docker-compose.yml) from the repository root.

~~~sh
git clone https://github.com/Kleshny77/dotnet-text-scanner.git
cd dotnet-text-scanner
docker compose up --build
~~~

Open the [API Gateway Swagger UI](http://localhost:8080/swagger/index.html). Upload the [sample file](FileExample.txt) with `POST /upload`, copy the returned `id`, and call `GET /analysis` with that ID.

The service generates the word cloud locally as SVG. Uploaded text stays inside the project services. Compose publishes ports on loopback, and its PostgreSQL settings are for local coursework.

## REST API

| Method | Parameters | Result |
|---|---|---|
| `POST /upload` | `file` field in `multipart/form-data` | File ID and metadata |
| `GET /download` | `id` | Original file |
| `GET /analysis` | `id` | Calculates and stores statistics |
| `GET /get` | `id` | Previously saved statistics |
| `GET /wordcloud` | `id` | Word cloud as SVG |

Example upload from the repository root

~~~sh
curl -F 'file=@FileExample.txt' http://localhost:8080/upload
~~~

## Components

| Component | Role |
|---|---|
| [API Gateway](ApiGateway/Controllers/GatewayController.cs) | Accepts client requests and calls the storage and analysis services. |
| [File Storage Service](FileStorageService/Controllers/FileController.cs) | Saves files and stores their metadata in PostgreSQL. |
| [File Analysis Service](FileAnalysisService/Controllers/AnalysisController.cs) | Calculates text statistics, stores results in PostgreSQL, and generates the word cloud locally. |
| [Common.Models](Common.Models) | Shared models for file metadata and analysis results. |

Use the [Visual Studio solution](TextScannerSolution.sln) to build the application and browse its source. View all three service logs with `docker compose logs apigateway filestorageservice fileanalysisservice`.
