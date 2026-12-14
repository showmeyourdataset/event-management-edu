namespace event_management_edu.Models;

/// <summary>
/// Мероприятие
/// </summary>
public class Event(int id, string title, string? description, DateTime startAt, DateTime endAt)
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public int Id { get; } = id;

    /// <summary>
    /// Наименование
    /// </summary>
    public string Title { get; } = title;

    /// <summary>
    /// Описание
    /// </summary>
    public string? Description { get; } = description;

    /// <summary>
    /// Дата начала
    /// </summary>
    public DateTime StartAt { get; } = startAt;

    /// <summary>
    /// Дата окончания
    /// </summary>
    public DateTime EndAt { get; } = endAt;

    /// <summary>
    /// Хеш-код мероприятия
    /// </summary>
    /// <returns>Хеш-код идентификатора</returns>
    public override int GetHashCode() => Id.GetHashCode();

    /// <summary>
    /// Сравнить мероприятия по идентификатору
    /// </summary>
    /// <param name="other">Другое мероприятие</param>
    /// <returns>true, если идентификаторы совпадают</returns>
    public bool Equals(Event other) => other is not null && Id == other.Id;

    /// <summary>
    /// Сравнить мероприятие с произвольным объектом
    /// </summary>
    /// <param name="obj">Объект для сравнения</param>
    /// <returns>true, если объект является мероприятием с тем же идентификатором</returns>
    public override bool Equals(object? obj) => obj is Event other && Equals(other);
}
