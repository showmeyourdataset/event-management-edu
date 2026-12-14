using event_management_edu.Models;

namespace event_management_edu.Services.Interfaces;

/// <summary>
/// Сервис мероприятий
/// </summary>
public interface IEventsService
{
    /// <summary>
    /// Получить список всех мероприятий
    /// </summary>
    /// <returns>Список мероприятий</returns>
    List<Event> GetEvents();

    /// <summary>
    /// Получить мероприятие по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор мероприятия</param>
    /// <returns>Найденное мероприятие или null, если мероприятия нет</returns>
    Event? GetEvent(int id);

    /// <summary>
    /// Добавить мероприятие
    /// </summary>
    /// <param name="newEvent">Данные нового мероприятия; идентификатор присваивается сервисом</param>
    /// <returns>Добавленное мероприятие с присвоенным идентификатором</returns>
    Event AddEvent(Event newEvent);

    /// <summary>
    /// Изменить мероприятие
    /// </summary>
    /// <param name="id">Идентификатор мероприятия</param>
    /// <param name="newEvent">Новые данные мероприятия</param>
    /// <returns>Изменённое мероприятие или null, если мероприятия нет</returns>
    Event? ChangeEvent(int id, Event newEvent);

    /// <summary>
    /// Удалить мероприятие
    /// </summary>
    /// <param name="id">Идентификатор мероприятия</param>
    /// <returns>true, если мероприятие было удалено</returns>
    bool RemoveEvent(int id);
}
