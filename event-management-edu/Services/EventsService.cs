using event_management_edu.Models;
using event_management_edu.Services.Interfaces;

namespace event_management_edu.Services;

public class EventsService : IEventsService
{
    private static readonly Dictionary<int, Event> Events = [];
    private static readonly object Sync = new();
    private static int _nextId;

    public List<Event> GetEvents()
    {
        lock (Sync)
        {
            return [.. Events.Values];
        }
    }

    public Event? GetEvent(int id)
    {
        lock (Sync)
        {
            return Events.GetValueOrDefault(id);
        }
    }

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

    public bool RemoveEvent(int id)
    {
        lock (Sync)
        {
            return Events.Remove(id);
        }
    }
}
