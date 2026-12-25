# Описание API

[← Назад к README](../README.md)

Описание всех endpoints сервера, включая примеры запросов через `curl`.

## Базовый URL

`http://localhost:5114`

(Порт может отличаться при запуске через терминал — смотри консоль сервера.)

## Аутентификация

Все endpoints, кроме регистрации, входа и продления access-токена, требуют заголовок `Authorization` с access-токеном:

```text
Authorization: Bearer <accessToken>
```

Токены выдаёт вход (`POST /auth/login`): в ответе приходят `accessToken`, `refreshToken` и поле `type` со значением `Bearer`.

- **Access-токен** живёт 15 минут и предъявляется в каждом запросе.
- **Refresh-токен** живёт 6 часов и используется только для продления.

Когда access-токен истёк, его продлевают по refresh-токену через `POST /auth/access-token`. Этот endpoint доступен без авторизации, потому что предъявить на нём нечего: access-токен уже недействителен. Если продлить не удалось, значит истёк и refresh — нужно войти заново.

Когда до истечения refresh-токена осталось меньше часа, его можно продлить через `POST /auth/refresh-token`. Этот endpoint требует авторизации: он выдаёт новую пару токенов пользователю, который уже подтвердил свою личность действующим access-токеном.

Внутри токена лежат утверждения (claims):

- `sub` — UUID пользователя;
- `token_type` — назначение токена: `access` или `refresh`;
- `exp` — момент истечения;
- `iss`, `aud` — издатель и аудитория.

Refresh-токен нельзя предъявить вместо access-токена: назначение проверяется при валидации, и такой запрос получит `401`.

## Регистрация

**POST** `/auth/signup`

Создаёт нового пользователя. Пароль хешируется.

**Тело запроса:**

```json
{
  "login": "testuser",
  "password": "testpass"
}
```

`login` и `password` обязательны, не длиннее 50 символов.

Ответ: `200 OK` (пустое тело).

Ошибка: `400 Bad Request`, если логин уже занят или данные не прошли валидацию (формат ответа описан в разделе «Формат ошибок»).

Пример:

```bash
curl -X POST http://localhost:5114/auth/signup -H "Content-Type: application/json" -d "{\"login\":\"testuser\",\"password\":\"testpass\"}"
```

Пример ответа при занятом логине:

```json
{
  "message": "Логин уже занят."
}
```

## Вход

**POST** `/auth/login`

Проверяет логин и пароль из тела запроса и возвращает пару токенов.

**Тело запроса:**

```json
{
  "login": "testuser",
  "password": "testpass"
}
```

Ответ: `200 OK` с парой токенов или `401 Unauthorized`, если логин не найден или пароль неверен.

Пример:

```bash
curl -X POST http://localhost:5114/auth/login -H "Content-Type: application/json" -d "{\"login\":\"testuser\",\"password\":\"testpass\"}"
```

Ответ:

```json
{
  "type": "Bearer",
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJkMThmNzZmMC1kMWQxLTRlYjctODQzNy0wMGY3NjI5ZGFmYTciLCJ0b2tlbl90eXBlIjoiYWNjZXNzIiwiZXhwIjoxNzk4MjE1OTA3LCJpc3MiOiJ0aWN0YWN0b2Utc2VydmVyIiwiYXVkIjoidGljdGFjdG9lLWNsaWVudCJ9.XnqIMTVeUZmm0KCu1xy9Mqr1BSZQgOR0Nyz0A9XkPQQ",
  "refreshToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJkMThmNzZmMC1kMWQxLTRlYjctODQzNy0wMGY3NjI5ZGFmYTciLCJ0b2tlbl90eXBlIjoicmVmcmVzaCIsImV4cCI6MTc5ODIzNjYwNywiaXNzIjoidGljdGFjdG9lLXNlcnZlciIsImF1ZCI6InRpY3RhY3RvZS1jbGllbnQifQ.Jw5yAwxVpoMxoOyFmFU4EEMcHFPrroiz2WRUs-dVQ-g"
}
```

## Продление access-токена

**POST** `/auth/access-token`

Доступен без авторизации. Принимает refresh-токен и возвращает новый access-токен; refresh-токен остаётся прежним.

**Тело запроса:**

```json
{
  "refreshToken": "eyJhbGciOiJIUzI1NiIs..."
}
```

Ответ: `200 OK` с новой парой (в поле `refreshToken` — тот же самый токен) или `401 Unauthorized`, если refresh-токен недействителен или истёк.

Пример:

```bash
curl -X POST http://localhost:5114/auth/access-token -H "Content-Type: application/json" -d "{\"refreshToken\":\"eyJhbGciOiJIUzI1NiIs...\"}"
```

Ошибки:

```json
{ "message": "Токен обновления не передан." }
{ "message": "Недействительный токен обновления." }
```

## Продление refresh-токена

**POST** `/auth/refresh-token`

Требует авторизации: в заголовке — действующий access-токен, в теле — действующий refresh-токен. Возвращает новую пару токенов.

**Заголовок:** `Authorization: Bearer <accessToken>`

**Тело запроса:**

```json
{
  "refreshToken": "eyJhbGciOiJIUzI1NiIs..."
}
```

Ответ: `200 OK` с новой парой или `401 Unauthorized`, если refresh-токен недействителен, истёк или принадлежит другому пользователю.

Пример:

```bash
curl -X POST http://localhost:5114/auth/refresh-token -H "Content-Type: application/json" -H "Authorization: Bearer <accessToken>" -d "{\"refreshToken\":\"eyJhbGciOiJIUzI1NiIs...\"}"
```

## Текущий пользователь

**GET** `/user/me`

Возвращает сведения о владельце access-токена.

**Заголовок:** `Authorization: Bearer <accessToken>`

Ответ: `200 OK` с `UserDto` или `404 Not Found`, если пользователя уже нет в базе.

Пример:

```bash
curl -X GET http://localhost:5114/user/me -H "Authorization: Bearer <accessToken>"
```

Ответ:

```json
{
  "id": "d18f76f0-d1d1-4eb7-8437-00f7629dafa7",
  "login": "testuser"
}
```

## Создание игры

**POST** `/game/new`

Создаёт новую игру. Если `difficulty` передан — игра с компьютером, иначе — с человеком (ожидание второго игрока).

**Тело запроса:**

```json
{
  "playerSymbol": 1,
  "difficulty": 9
}
```

`playerSymbol`: `1` — X, `2` — O. `difficulty`: `null` — игра с человеком, `0`..`9` — сложность компьютера (глубина просчёта Минимакса).

Ответ: `200 OK` с игрой (`GameDto`) или `400 Bad Request`, если символ или сложность недопустимы.

### Пример: игра с компьютером

```bash
curl -X POST http://localhost:5114/game/new -H "Content-Type: application/json" -H "Authorization: Bearer <accessToken>" -d "{\"playerSymbol\":1,\"difficulty\":9}"
```

Ответ:

```json
{
  "id": "925e64eb-c61d-46a1-97f4-87c8682df85f",
  "creatorId": "d18f76f0-d1d1-4eb7-8437-00f7629dafa7",
  "field": { "cells": [[0,0,0],[0,0,0],[0,0,0]] },
  "playerXType": 1,
  "playerXId": "d18f76f0-d1d1-4eb7-8437-00f7629dafa7",
  "playerXLogin": "testuser",
  "playerOType": 2,
  "playerOId": null,
  "playerOLogin": null,
  "difficulty": 9,
  "state": 1,
  "currentTurnPlayerId": "d18f76f0-d1d1-4eb7-8437-00f7629dafa7",
  "winnerPlayerId": null,
  "createdAt": "2026-11-25T11:21:25.743566Z",
  "lastMoveAt": "2026-11-25T11:21:25.743582Z",
  "moveCount": 0
}
```

### Пример: игра с человеком

Можно явно передать `difficulty: null`:

```bash
curl -X POST http://localhost:5114/game/new -H "Content-Type: application/json" -H "Authorization: Bearer <accessToken>" -d "{\"playerSymbol\":1,\"difficulty\":null}"
```

Или вообще не передавать `difficulty` — результат будет тот же:

```bash
curl -X POST http://localhost:5114/game/new -H "Content-Type: application/json" -H "Authorization: Bearer <accessToken>" -d "{\"playerSymbol\":1}"
```

Ответ:

```json
{
  "id": "03d0c6a5-e631-488d-b4b8-7ec2cba330ab",
  "creatorId": "d18f76f0-d1d1-4eb7-8437-00f7629dafa7",
  "field": { "cells": [[0,0,0],[0,0,0],[0,0,0]] },
  "playerXType": 1,
  "playerXId": "d18f76f0-d1d1-4eb7-8437-00f7629dafa7",
  "playerXLogin": "testuser",
  "playerOType": 0,
  "playerOId": null,
  "playerOLogin": null,
  "difficulty": null,
  "state": 0,
  "currentTurnPlayerId": "d18f76f0-d1d1-4eb7-8437-00f7629dafa7",
  "winnerPlayerId": null,
  "createdAt": "2026-11-25T11:23:30.7282131Z",
  "lastMoveAt": "2026-11-25T11:23:30.7282135Z",
  "moveCount": 0
}
```

Важно: `playerOType` = `0` (None), `state` = `0` (WaitingForPlayers) — игра ждёт второго игрока. Именно к этой игре можно присоединиться через `/game/join`.

## Присоединение к игре

**POST** `/game/join`

Присоединяет текущего пользователя к игре в состоянии `WaitingForPlayers`.

**Тело запроса:**

```json
{
  "gameId": "03d0c6a5-e631-488d-b4b8-7ec2cba330ab"
}
```

Ответ: `200 OK` или `400 Bad Request`.

Пример:

```bash
curl -X POST http://localhost:5114/game/join -H "Content-Type: application/json" -H "Authorization: Bearer <accessToken>" -d "{\"gameId\":\"03d0c6a5-e631-488d-b4b8-7ec2cba330ab\"}"
```

## Список доступных игр

**GET** `/game/available`

Возвращает игры в состоянии `WaitingForPlayers`, где создатель — не текущий пользователь.

Ответ: `200 OK` с массивом `AvailableGameDto`.

Пример:

```bash
curl -X GET http://localhost:5114/game/available -H "Authorization: Bearer <accessToken>"
```

Ответ:

```json
[
  {
    "id": "03d0c6a5-e631-488d-b4b8-7ec2cba330ab",
    "creatorLogin": "player2",
    "creatorSymbol": 2,
    "createdAt": "2026-11-25T11:23:30.728213Z"
  }
]
```

## Список моих игр

**GET** `/game/my`

Возвращает незавершённые игры, где текущий пользователь — участник.

Ответ: `200 OK` с массивом `GameDto`.

Пример:

```bash
curl -X GET http://localhost:5114/game/my -H "Authorization: Bearer <accessToken>"
```

## История игр

**GET** `/game/history`

Возвращает завершённые игры текущего пользователя: и победы, и поражения, и ничьи. Партии, где пользователь играл против компьютера, тоже попадают в историю.

Сортировка — по дате создания, свежие сверху.

Ответ: `200 OK` с массивом `GameDto`.

Пример:

```bash
curl -X GET http://localhost:5114/game/history -H "Authorization: Bearer <accessToken>"
```

Ответ:

```json
[
  {
    "id": "8d1d3feb-370c-4625-aedc-8dfa24a25de4",
    "creatorId": "34ff12ea-b635-44a3-aada-d132805d3f1b",
    "field": { "cells": [[0,0,1],[0,0,0],[0,0,0]] },
    "playerXType": 2,
    "playerXId": null,
    "playerXLogin": null,
    "playerOType": 1,
    "playerOId": "34ff12ea-b635-44a3-aada-d132805d3f1b",
    "playerOLogin": "tester1",
    "difficulty": 0,
    "state": 3,
    "currentTurnPlayerId": "34ff12ea-b635-44a3-aada-d132805d3f1b",
    "winnerPlayerId": "34ff12ea-b635-44a3-aada-d132805d3f1b",
    "createdAt": "2026-12-24T16:07:25.203862Z",
    "lastMoveAt": "2026-12-24T16:07:25.205675Z",
    "moveCount": 1
  }
]
```

## Таблица лидеров

**GET** `/game/leaderboard?count=N`

Возвращает первых N игроков, отсортированных по отношению побед к сумме поражений и ничьих.

`count` обязателен и должен быть целым числом от 1 до 100.

Как считается отношение: победы, делённые на сумму поражений и ничьих. Если поражений и ничьих нет, отношение не определено — в ответе в поле `winRatio` приходит `null`. Такие игроки (ни разу не проигравшие и не игравшие вничью) стоят в таблице первыми, а между собой сортируются по числу побед.

Игроки без единой завершённой партии в таблицу не попадают.

Порядок сортировки: сначала игроки с неопределённым отношением (по убыванию побед), затем остальные по убыванию отношения, при равенстве — по убыванию побед, при равенстве и этого — по идентификатору.

Ответ: `200 OK` с массивом `LeaderboardEntryDto`.

Пример:

```bash
curl -X GET "http://localhost:5114/game/leaderboard?count=10" -H "Authorization: Bearer <accessToken>"
```

Ответ:

```json
[
  {
    "userId": "94e60c53-ac88-46de-9852-9a98dd8290f4",
    "login": "winner2",
    "winRatio": null,
    "wins": 1,
    "losses": 0,
    "draws": 0
  },
  {
    "userId": "34ff12ea-b635-44a3-aada-d132805d3f1b",
    "login": "tester1",
    "winRatio": 1,
    "wins": 1,
    "losses": 0,
    "draws": 1
  },
  {
    "userId": "128801c2-6dfc-4ee0-ab9b-aaebf2979b03",
    "login": "player1",
    "winRatio": 0.5714285714285714,
    "wins": 4,
    "losses": 4,
    "draws": 3
  }
]
```

Ошибки:

```json
{ "message": "Количество игроков не передано." }
{ "message": "Количество игроков должно быть от 1 до 100." }
```

## Ход игрока

**POST** `/game/{id}/move`

Делает ход в игре. Если после хода игра продолжается и ход компьютера — компьютер отвечает автоматически.

**Параметр пути:** `id` — идентификатор игры.

**Тело запроса:** `GameFieldDto` — поле после хода.

```json
{
  "cells": [[1,0,0],[0,0,0],[0,0,0]]
}
```

Ответ: `200 OK` или `400 Bad Request`.

Требования к телу запроса (`GameFieldDto`):

- `cells` обязателен, ровно 3 строки по 3 клетки;
- значения клеток: `0` — пусто, `1` — X, `2` — O;
- ход принимается, только если сейчас очередь этого игрока, и он меняет ровно одну пустую клетку на свой символ.

Возможные сообщения:

```json
{ "message": "Игровое поле не передано." }
{ "message": "Игровое поле должно содержать 3 строки." }
{ "message": "Строка 2 должна содержать 3 клетки." }
{ "message": "Недопустимое значение клетки (1;1)." }
{ "message": "Некорректный ход." }
```

Пример:

```bash
curl -X POST http://localhost:5114/game/925e64eb-c61d-46a1-97f4-87c8682df85f/move -H "Content-Type: application/json" -H "Authorization: Bearer <accessToken>" -d "{\"cells\":[[1,0,0],[0,0,0],[0,0,0]]}"
```

## Получение игры

**GET** `/game/{id}`

Возвращает актуальное состояние игры.

**Параметр пути:** `id` — идентификатор игры.

Ответ: `200 OK` с `GameDto` или `404 Not Found`.

Пример:

```bash
curl -X GET http://localhost:5114/game/925e64eb-c61d-46a1-97f4-87c8682df85f -H "Authorization: Bearer <accessToken>"
```

## Получение информации о пользователе

**GET** `/user/{id}`

Возвращает логин пользователя по UUID.

**Параметр пути:** `id` — UUID пользователя.

Ответ: `200 OK` с `UserDto` или `404 Not Found`.

Пример:

```bash
curl -X GET http://localhost:5114/user/d18f76f0-d1d1-4eb7-8437-00f7629dafa7 -H "Authorization: Bearer <accessToken>"
```

Ответ:

```json
{
  "id": "d18f76f0-d1d1-4eb7-8437-00f7629dafa7",
  "login": "testuser"
}
```

## Коды состояния

| Код | Описание |
|-----|----------|
| 200 | Успех |
| 400 | Некорректный запрос: неверное тело, некорректное поле, некорректный ход, занятый логин, не удалось присоединиться, недопустимое количество игроков |
| 401 | Не авторизован (нет заголовка `Authorization`, токен недействителен или истёк) либо неверный логин и пароль, либо недействительный токен обновления |
| 404 | Не найдено: игра или пользователь (`{"message":"Игра не найдена."}` / `{"message":"Пользователь не найден."}`) |
| 500 | Внутренняя ошибка сервера |

## Формат ошибок

Все ошибки возвращаются в формате:

```json
{
  "message": "Текст ошибки"
}
```

Пример:

```json
{
  "message": "Некорректный ход."
}
```

Единственное исключение из формата — `401` от механизма аутентификации: он формируется фреймворком до контроллера, тело ответа пустое. Такой `401` приходит, когда токен не передан, недействителен или истёк. `401` от самих контроллеров (неверный логин или пароль, недействительный токен обновления) приходит с телом в общем формате.

## Перечисления (enum)

**CellState** (состояние клетки):
- `0` — Empty (пусто)
- `1` — X (крестик)
- `2` — O (нолик)

**GameState** (состояние игры):
- `0` — WaitingForPlayers (ожидание игроков)
- `1` — PlayerTurn (ход игрока)
- `2` — Draw (ничья)
- `3` — PlayerWon (победа игрока)

**PlayerType** (тип игрока):
- `0` — None (слот пуст)
- `1` — Human (человек)
- `2` — Computer (компьютер)