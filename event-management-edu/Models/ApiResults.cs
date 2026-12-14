using System.Net;

namespace event_management_edu.Models;

/// <summary>
/// Фабрика ответов API
/// </summary>
public static class ApiResults
{
    /// <summary>
    /// Успешный ответ 200 с данными
    /// </summary>
    public static ApiResult<T> Ok<T>(T data, string message = "") =>
        new()
        {
            Success = true,
            StatusCode = HttpStatusCode.OK,
            Message = message,
            Data = data
        };

    /// <summary>
    /// Успешный ответ 201 с данными
    /// </summary>
    public static ApiResult<T> Created<T>(T data, string message = "") =>
        new()
        {
            Success = true,
            StatusCode = HttpStatusCode.Created,
            Message = message,
            Data = data
        };

    /// <summary>
    /// Ответ с ошибкой без данных
    /// </summary>
    public static ApiResult Fail(HttpStatusCode statusCode, string message) =>
        new()
        {
            Success = false,
            StatusCode = statusCode,
            Message = message
        };

    /// <summary>
    /// Ответ с ошибкой и дополнительными данными (например, ошибками валидации)
    /// </summary>
    public static ApiResult<T> Fail<T>(HttpStatusCode statusCode, string message, T data) =>
        new()
        {
            Success = false,
            StatusCode = statusCode,
            Message = message,
            Data = data
        };
}
