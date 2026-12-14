using System.Net;

namespace event_management_edu.Models;

/// <summary>
/// Базовые поля ответа API
/// </summary>
public class ApiBaseResult
{
    /// <summary>
    /// Флаг, указывающий на успешность выполненного запроса
    /// </summary>
    public required bool Success { get; init; }

    /// <summary>
    /// Возвращаемый HTTP-код
    /// </summary>
    public required HttpStatusCode StatusCode { get; init; }

    /// <summary>
    /// Дата и время ответа (UTC)
    /// </summary>
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;

    /// <summary>
    /// Сообщение: описание ошибки или комментарий к успешному ответу
    /// </summary>
    public required string Message { get; init; }
}

/// <summary>
/// Ответ API с возвращаемыми данными
/// </summary>
public class ApiResult<T> : ApiBaseResult
{
    /// <summary>
    /// Возвращаемые данные метода
    /// </summary>
    public required T Data { get; init; }
}

/// <summary>
/// Ответ API без возвращаемых данных
/// </summary>
public class ApiResult : ApiBaseResult
{
}
