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

| Метод  | Путь         | Успех                    | Ошибки   |
|--------|--------------|--------------------------|----------|
| GET    | `/events`      | 200, массив событий      | —        |
| GET    | `/events/{id}` | 200, событие             | 404      |
| POST   | `/events`      | 201 + заголовок `Location` | 400    |
| PUT    | `/events/{id}` | 200, обновлённое событие | 400, 404 |
| DELETE | `/events/{id}` | 204                      | 404      |

Регистр пути не важен: `/events` и `/Events` — один маршрут.

## Модель события

| Поле          | Тип      | Обязательно | Примечание                 |
|---------------|----------|-------------|----------------------------|
| `id`          | int      | —           | выдаёт сервер при создании |
| `title`       | string   | да          | не пустое и не из пробелов |
| `description` | string   | нет         |                            |
| `startAt`     | DateTime | да          |                            |
| `endAt`       | DateTime | да          | строго позже `startAt`     |

Нарушение правил → `400` с `application/problem+json`, список полей в `errors`.

## Пример

```bash
curl -X POST http://localhost:5176/events \
  -H "Content-Type: application/json" \
  -d '{"title":"Demo","description":"d","startAt":"2026-01-10T10:00:00Z","endAt":"2026-01-10T12:00:00Z"}'
```

Ответ `201 Created`, заголовок `Location: http://localhost:5176/events/1`:

```json
{"id":1,"title":"Demo","description":"d","startAt":"2026-01-10T10:00:00Z","endAt":"2026-01-10T12:00:00Z"}
```
