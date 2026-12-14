using event_management_edu.Models;
using event_management_edu.Services.Interfaces;

namespace event_management_edu.Services;

/// <summary>
/// Сервис мероприятий, хранящий данные в памяти процесса
/// </summary>
/// <remarks>
/// Данные общие для всех экземпляров (<see langword="static"/>), доступ синхронизирован блокировкой.
/// </remarks>
public class EventsService : IEventsService
{
    private static readonly Dictionary<int, Event> Events = [];
    private static readonly Lock Sync = new();
    private static int _nextId;

    /// <inheritdoc/>
    public List<Event> GetEvents()
    {
        lock (Sync)
        {
            return [.. Events.Values];
        }
    }

    /// <inheritdoc/>
    public Event? GetEvent(int id)
    {
        lock (Sync)
        {
            return Events.GetValueOrDefault(id);
        }
    }

    /// <inheritdoc/>
    public Event AddEvent(Event newEvent)
    {
        lock (Sync)
        {
            var id = ++_nextId;
            var addedEvent = new Event(id, newEvent.Title, newEvent.Description, newEvent.StartAt, newEvent.EndAt);
            Events[id] = addedEvent;

            return addedEvent;
        }
    }

    /// <inheritdoc/>
    public Event? ChangeEvent(int id, Event newEvent)
    {
        lock (Sync)
        {
            if (!Events.ContainsKey(id))
                return null;

            var changedEvent = new Event(id, newEvent.Title, newEvent.Description, newEvent.StartAt, newEvent.EndAt);
            Events[id] = changedEvent;
            return changedEvent;
        }
    }

    /// <inheritdoc/>
    public bool RemoveEvent(int id)
    {
        lock (Sync)
        {
            return Events.Remove(id);
        }
    }
}
