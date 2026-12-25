# Docker: сборка и запуск

[← Назад к README](../README.md)

Описание Docker-сети проекта.

## Архитектура Docker-сети

В `docker-compose.yml` описаны пять сервисов:

| Сервис | Что делает | Порт |
|---|---|---|
| `postgres` | PostgreSQL 18 (Alpine). Хранит данные в томе `pgdata`. | 5432 (проброшен на хост) |
| `migrator` | Применяет миграции EF Core к базе и завершается. | — |
| `server` | ASP.NET Core Web API. | 8080 (внутри сети) |
| `client` | Blazor WebAssembly, раздаваемый через nginx. | 80 (внутри сети) |
| `proxy` | Внешний nginx. Единственная точка входа для браузера. | 80 (наружу 8080) |

`proxy` маршрутизирует запросы:

- `/` — отдаёт статику Blazor из `client`.
- `/auth/`, `/user/`, `/game/` — проксирует в `server` (API).
- `/swagger` — проксирует в `server` (Swagger UI, только в Development).

`migrator` — собирается на основе `efbundle` (самодостаточный бинарник с миграциями). Запускается после `postgres`, применяет миграции и завершается. Сервер стартует только после успешного завершения мигратора (`depends_on: service_completed_successfully`).

Ключ подписи токенов сервер получает переменной окружения `Jwt__Key`. В compose-файлах задано несекретное значение для локального запуска; в настоящем окружении его передают через секреты.

## Запуск Production (локальная сборка)

```bash
docker compose up --build
```

Или в фоне:

```bash
docker compose up -d --build
```

- Игра: http://localhost:8080

## Запуск Production (из GHCR)

Если образы уже опубликованы в GHCR:

```bash
docker compose -f docker-compose.ghcr.yml up
```

Или в фоне:

```bash
docker compose -f docker-compose.ghcr.yml up -d
```

## Запуск Development (игра + Swagger)

```bash
# bash
ENV=Development docker compose up --build
```

```powershell
# powershell
$env:ENV="Development"; docker compose up --build
```

- Игра: http://localhost:8080
- Swagger: http://localhost:8080/swagger

## Остановка

```bash
docker compose down
```

Или, если запускали из GHCR:

```bash
docker compose -f docker-compose.ghcr.yml down
```

## Сборка образов по отдельности

`Dockerfile` используют multi-stage build:

- `setup` — установка зависимостей и копирование кода.
- `checkstyle` — проверка стиля.
- `test` — тесты.
- `publish` — сборка артефакта.
- `production` — финальный образ.

**Сервер:**

```bash
docker build -f TicTacToe.Server/Dockerfile --target production -t tictactoe-server .
```

**Клиент:**

```bash
docker build -f TicTacToe.Client/Dockerfile --target production -t tictactoe-client .
```

**Прокси:**

```bash
docker build -f nginx-proxy/Dockerfile -t tictactoe-proxy .
```

**Мигратор:**

```bash
docker build -f migrations/Dockerfile -t tictactoe-migrator .
```

**PostgreSQL:**

```bash
docker build -f postgres/Dockerfile -t tictactoe-postgres .
```

## Запуск контейнеров вручную

Если хочется запустить контейнеры по отдельности.

**1. Создание сети:**

```bash
docker network create tictactoe-net
```

**2. Запуск PostgreSQL:**

```bash
docker run -d --name postgres --network tictactoe-net -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=secret -e POSTGRES_DB=tictactoe -v pgdata:/var/lib/postgresql tictactoe-postgres
```

Подождать, пока контейнер станет `healthy`:

```bash
docker ps --filter name=postgres
```

**3. Запуск мигратора:**

```bash
docker run --rm --network tictactoe-net -e ConnectionStrings__DefaultConnection="Host=postgres;Port=5432;Database=tictactoe;Username=postgres;Password=secret" tictactoe-migrator
```

Мигратор применит миграции и завершится (`Exited (0)`).

**4. Запуск сервера:**

```bash
# Production
docker run -d --name server --network tictactoe-net -e CorsOrigins=http://localhost:8080 -e ConnectionStrings__DefaultConnection="Host=postgres;Port=5432;Database=tictactoe;Username=postgres;Password=secret" tictactoe-server
```

```bash
# Development (с Swagger)
docker run -d --name server --network tictactoe-net -e ASPNETCORE_ENVIRONMENT=Development -e CorsOrigins=http://localhost:8080 -e ConnectionStrings__DefaultConnection="Host=postgres;Port=5432;Database=tictactoe;Username=postgres;Password=secret" tictactoe-server
```

**5. Запуск клиента:**

```bash
docker run -d --name client --network tictactoe-net tictactoe-client
```

**6. Запуск прокси:**

```bash
docker run -d --name proxy --network tictactoe-net -p 8080:80 tictactoe-proxy
```

- Игра: открыть http://localhost:8080 в браузере.
- Swagger (если сервер запущен в Development): открыть http://localhost:8080/swagger.

**Остановка и удаление:**

```bash
docker stop proxy server client postgres
docker rm proxy server client postgres
docker volume rm pgdata
docker network rm tictactoe-net
```

## CI/CD

CI/CD настроен в `.github/workflows/tictactoe-aspnet.yml`.

**CI (при push и pull request):**

1. Сборка образа PostgreSQL.
2. Сборка сервера (все стадии: setup, checkstyle, test, publish, production).
3. Smoke-тест сервера.
4. Сборка мигратора.
5. Сборка клиента (все стадии).
6. Smoke-тест клиента.
7. Сборка прокси.
8. Интеграционная проверка Production.
9. Интеграционная проверка Development.

**CD (при push в `main`):**

Публикация всех образов в GHCR:

- `ghcr.io/von-neyman/tictactoe-aspnet-postgres:latest`
- `ghcr.io/von-neyman/tictactoe-aspnet-migrator:latest`
- `ghcr.io/von-neyman/tictactoe-aspnet-server:latest`
- `ghcr.io/von-neyman/tictactoe-aspnet-client:latest`
- `ghcr.io/von-neyman/tictactoe-aspnet-proxy:latest`

**Dockle:** в проекте есть `.dockleignore` с пояснениями, какие предупреждения безопасности осознанно приняты (например, root в nginx-образе нужен для занятия порта 80).