# event-management-edu

REST API для управления мероприятиями на ASP.NET Core Web API (.NET 11).
CRUD поверх хранилища в памяти процесса: данные живут, пока запущено приложение,
и сбрасываются при перезапуске.

## Требования

- .NET SDK 11.0 (`dotnet --version` → `11.x`)

## Запуск

```bash
git clone https://github.com/showmeyourdataset/event-management-edu.git
cd event-management-edu
git checkout sprint-1
dotnet run --project event-management-edu
```

- API: http://localhost:5176
- Swagger UI: http://localhost:5176/swagger

Порт задан в `event-management-edu/Properties/launchSettings.json` (профиль `http`).
Другой порт (любой свободный), например: `dotnet run --project event-management-edu --urls http://127.0.0.1:5099`.

## Окружение и Swagger

Swagger подключён только в окружении `Development` — это проверка переменной
`ASPNETCORE_ENVIRONMENT` в `Program.cs`, код менять не нужно. Достаточно задать
переменную перед запуском:

```powershell
$env:ASPNETCORE_ENVIRONMENT='Development'
dotnet run --project event-management-edu --no-launch-profile
```

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet run --project event-management-edu --no-launch-profile
```

Или короче: `dotnet run --project event-management-edu -e ASPNETCORE_ENVIRONMENT=Development`.

Без переменной (и у опубликованного приложения) окружение — `Production`: API
работает, `/swagger` отвечает 404. Явно: `$env:ASPNETCORE_ENVIRONMENT='Production'`.

## Эндпоинты

| Метод  | Путь           | Успех                                        | Ошибки   |
|--------|----------------|----------------------------------------------|----------|
| GET    | `/events`      | 200, `data` — массив событий                 | —        |
| GET    | `/events/{id}` | 200, `data` — событие                        | 404      |
| POST   | `/events`      | 201 + `Location`, `data` — созданное событие | 400      |
| PUT    | `/events/{id}` | 200, `data` — обновлённое событие            | 400, 404 |
| DELETE | `/events/{id}` | 204, тело пустое                             | 404      |

Регистр пути не важен: `/events` и `/Events` — один маршрут.

## Формат ответа

Тело обёрнуто в конверт `ApiResult` (`Content-Type: application/json; charset=utf-8`).
Пример — ответ `GET /events`:

```json
{
  "data": [
    {
      "id": 1,
      "title": "Demo",
      "description": "d",
      "startAt": "2026-01-10T10:00:00Z",
      "endAt": "2026-01-10T12:00:00Z"
    }
  ],
  "success": true,
  "statusCode": 200,
  "timestamp": "2026-01-10T12:00:00.1234567Z",
  "message": ""
}
```

| Поле         | Тип            | Примечание                                                     |
|--------------|----------------|----------------------------------------------------------------|
| `data`       | объект, массив | полезная нагрузка; в ответах без данных поле отсутствует        |
| `success`    | bool           | `true` для 2xx, `false` для ошибок                              |
| `statusCode` | int            | дублирует HTTP-статус                                           |
| `timestamp`  | DateTime (UTC) | момент формирования ответа                                      |
| `message`    | string         | текст ошибки, при успехе — пустая строка                        |

Два исключения: `204 No Content` приходит с пустым телом, без конверта;
ответ `Fail` без данных (например, `404`) поля `data` не содержит вовсе —
`{"success":false,"statusCode":404,"timestamp":"...","message":"Событие с ID 42 не найдено"}`.

## Модель события

| Поле          | Тип      | Обязательно | Примечание                 |
|---------------|----------|-------------|----------------------------|
| `id`          | int      | —           | выдаёт сервер при создании |
| `title`       | string   | да          | не пустое и не из пробелов |
| `description` | string   | нет         |                            |
| `startAt`     | DateTime | да          |                            |
| `endAt`       | DateTime | да          | строго позже `startAt`     |

Нарушение правил модели → `400` в том же конверте: `success = false`,
`message = "One or more validation errors occurred."`, а `data` — объект,
где ключ — имя поля, значение — массив сообщений:

```json
{
  "data": { "Title": ["Title is required"] },
  "success": false,
  "statusCode": 400,
  "timestamp": "2026-01-10T12:00:00.1234567Z",
  "message": "One or more validation errors occurred."
}
```

Так же отвечают неразбираемое тело (`data` с ключом `$`) и нечисловой `id`
в пути (`data` с ключом `id`). Для отсутствующего события — `404` с `message`
вида `Событие с ID 42 не найдено` и без поля `data`.

Исключение — ошибки, которые отдаёт сам `[ApiController]` до вызова
контроллера: например, `415 Unsupported Media Type` при пустом теле или
неподдерживаемом `Content-Type`. Они приходят в формате
`application/problem+json` с полями `type`, `title`, `status`, `traceId`.

## Пример

```bash
curl -X POST http://localhost:5176/events \
  -H "Content-Type: application/json" \
  -d '{"title":"Demo","description":"d","startAt":"2026-01-10T10:00:00Z","endAt":"2026-01-10T12:00:00Z"}'
```

Ответ `201 Created`, заголовок `Location: http://localhost:5176/events/1`:

```json
{
  "data": {
    "id": 1,
    "title": "Demo",
    "description": "d",
    "startAt": "2026-01-10T10:00:00Z",
    "endAt": "2026-01-10T12:00:00Z"
  },
  "success": true,
  "statusCode": 201,
  "timestamp": "2026-01-10T12:00:00.1234567Z",
  "message": ""
}
```
