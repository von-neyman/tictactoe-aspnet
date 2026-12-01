# Работа с контейнерной базой данных

[← Назад к README](../README.md)

Использование PostgreSQL в Docker для локальной разработки. Сервер и клиент запускаются на хосте, а база данных — в контейнере.

## Зачем это нужно

Если не хочется устанавливать PostgreSQL на свою машину, можно поднять его в Docker и подключиться к нему с хоста.

## Шаг 1: Остановить локальный PostgreSQL

Если установлен PostgreSQL на Windows, его нужно временно остановить, чтобы порт 5432 был свободен.

1. Нажать **Win+R**, ввести `services.msc`, нажать Enter.
2. Найти службу **`postgresql-x64-18`** (или похожую).
3. Правая кнопка → **Остановить**.

## Шаг 2: Запустить контейнер с PostgreSQL

В корне решения выполнить:

```bash
docker compose up -d postgres
```

Это запустит только сервис `postgres` из основного `docker-compose.yml`. Остальные контейнеры не запустятся.

## Шаг 3: Применить миграции к контейнерной БД

Так как контейнер создаётся с пустой базой, нужно применить миграции:

```bash
dotnet ef database update --project TicTacToe.Server --connection "Host=localhost;Port=5432;Database=tictactoe;Username=postgres;Password=secret"
```

Флаг `--connection` явно передаёт строку подключения, чтобы `dotnet ef` не использовал настройки из `appsettings.json` и User Secrets.

## Шаг 4: Переключить User Secrets на пароль контейнера

В `docker-compose.yml` пароль для PostgreSQL — `secret`. Чтобы сервер (запущенный на хосте) мог подключиться к контейнеру, нужно обновить User Secrets:

```bash
dotnet user-secrets remove "DbPassword" --project TicTacToe.Server
dotnet user-secrets set "DbPassword" "secret" --project TicTacToe.Server
dotnet user-secrets list --project TicTacToe.Server
```

## Шаг 5: Запустить сервер и клиент

Запустить сервер и клиент как обычно. Сервер подключится к контейнерной БД на `localhost:5432`.

## Возврат к локальной БД

**1. Остановить контейнер и удалить том (чтобы данные не мешали в следующий раз):**

```bash
docker compose down -v postgres
```

Данные PostgreSQL хранятся в томе `tictactoe_pgdata`.
Если не удалить его, при следующем запуске контейнер будет использовать старый пароль.
Проверить, что том удалён:

```bash
docker volume ls
```

**2. Вернуть пароль локального PostgreSQL в User Secrets:**

```bash
dotnet user-secrets remove "DbPassword" --project TicTacToe.Server
dotnet user-secrets set "DbPassword" "пароль" --project TicTacToe.Server
dotnet user-secrets list --project TicTacToe.Server
```

**3. Включить локальный PostgreSQL:**

1. Win+R → `services.msc`.
2. Найти службу `postgresql-x64-18`.
3. Правая кнопка → **Запустить**.

Теперь можно снова работать с локальной БД, как обычно.