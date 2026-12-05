# Text Scanner

**Русский** · [English](README.en.md)

Учебное приложение на .NET 8 для анализа текстовых файлов. Через REST API можно загрузить файл, получить число слов, абзацев и символов, скачать его или построить облако слов.

## Запуск

Понадобится Docker Compose. Из корня репозитория запусти [конфигурацию сервисов](docker-compose.yml).

~~~sh
git clone https://github.com/Kleshny77/dotnet-text-scanner.git
cd dotnet-text-scanner
docker compose up --build
~~~

После старта открой [Swagger API Gateway](http://localhost:8080/swagger/index.html). Загрузи [учебный файл](FileExample.txt) через `POST /upload`, скопируй полученный `id` и вызови `GET /analysis` с этим идентификатором.

Сервис строит облако слов локально в формате SVG. Содержимое загруженного файла остаётся в сервисах проекта. Порты Compose доступны только на локальном компьютере, а параметры PostgreSQL рассчитаны на учебный запуск.

## REST API

| Метод | Параметры | Результат |
|---|---|---|
| `POST /upload` | Поле `file`, `multipart/form-data` | ID файла и метаданные |
| `GET /download` | `id` | Исходный файл |
| `GET /analysis` | `id` | Расчёт и сохранение статистики |
| `GET /get` | `id` | Ранее сохранённая статистика |
| `GET /wordcloud` | `id` | Облако слов в SVG |

Пример загрузки из корня проекта

~~~sh
curl -F 'file=@FileExample.txt' http://localhost:8080/upload
~~~

## Компоненты

| Компонент | Что делает |
|---|---|
| [API Gateway](ApiGateway/Controllers/GatewayController.cs) | Принимает запросы клиента и вызывает сервисы хранения и анализа. |
| [File Storage Service](FileStorageService/Controllers/FileController.cs) | Сохраняет файлы и хранит их метаданные в PostgreSQL. |
| [File Analysis Service](FileAnalysisService/Controllers/AnalysisController.cs) | Считает статистику по тексту, сохраняет результат в PostgreSQL и строит облако слов локально. |
| [Common.Models](Common.Models) | Общие модели метаданных файлов и результатов анализа. |

Для сборки и навигации по коду есть [решение Visual Studio](TextScannerSolution.sln). Логи трёх сервисов доступны через `docker compose logs apigateway filestorageservice fileanalysisservice`.
