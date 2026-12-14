using System.ComponentModel.DataAnnotations;

namespace event_management_edu.Models;

/// <summary>
/// Данные мероприятия для создания и полного обновления; Id выдаёт сервер
/// </summary>
public class EventRequest : IValidatableObject
{
    /// <summary>
    /// Наименование
    /// </summary>
    [Required(ErrorMessage = "Title is required")]
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// Описание
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Дата начала
    /// </summary>
    [Required(ErrorMessage = "StartAt is required")]
    public DateTime StartAt { get; init; }

    /// <summary>
    /// Дата окончания
    /// </summary>
    [Required(ErrorMessage = "EndAt is required")]
    public DateTime EndAt { get; init; }

    /// <summary>
    /// Преобразует запрос в доменную модель с указанным идентификатором
    /// </summary>
    public Event ToEvent(int id) => new(id, Title, Description, StartAt, EndAt);

    /// <summary>
    /// Проверяет обязательность дат и порядок StartAt/EndAt
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartAt == default)
            yield return new ValidationResult("StartAt is required", [nameof(StartAt)]);

        if (EndAt == default)
            yield return new ValidationResult("EndAt is required", [nameof(EndAt)]);

        if (StartAt != default && EndAt != default && EndAt <= StartAt)
            yield return new ValidationResult("EndAt must be later than StartAt", [nameof(EndAt)]);
    }
}
