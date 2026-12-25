# Запуск проекта через терминал

[← Назад к README](../README.md)

Запуск сервера и клиента из терминала, без использования Visual Studio.

## Предварительные требования

- Установлен .NET SDK 8.0 или выше.
- PostgreSQL установлен и база данных `tictactoe` создана.
- Пароль от PostgreSQL сохранён в User Secrets.
- Ключ подписи JWT сохранён в User Secrets (`Jwt:Key`).

## Запуск сервера и клиента

Нужно открыть два терминала в корне решения.

**Терминал 1 — сервер:**

```bash
dotnet run --project TicTacToe.Server
```

**Терминал 2 — клиент:**

```bash
dotnet run --project TicTacToe.Client
```

При запуске в консоли выводятся порты, например:

```
Now listening on: http://localhost:5114   ← сервер
Now listening on: http://localhost:5122   ← клиент
```

Порты могут отличаться при каждом запуске. Их нужно указать в настройках.

## Настройка портов

В `TicTacToe.Client/wwwroot/appsettings.json` нужно указать адрес сервера (тот, что вывелся в консоли сервера):

```json
{
    "ServerUrl": "http://localhost:5114"
}
```

В `TicTacToe.Server/appsettings.Development.json` нужно указать адрес клиента в `CorsOrigins` (тот, что вывелся в консоли клиента):

```json
{
    "Logging": {
        "LogLevel": {
            "Default": "Information",
            "Microsoft.AspNetCore": "Warning"
        }
    },
    "CorsOrigins": "http://localhost:5122"
}
```

После изменения настроек нужно перезапустить оба проекта.

## Открыть в браузере

Далее нужно открыть в браузере адрес клиента (например, `http://localhost:5122`).

## Отличие от Visual Studio

При запуске через Visual Studio порты фиксированные (7175 и 7160) и уже прописаны в `appsettings.json` и `launchSettings.json`. При запуске через терминал порты назначаются динамически — их нужно обновлять в настройках вручную.