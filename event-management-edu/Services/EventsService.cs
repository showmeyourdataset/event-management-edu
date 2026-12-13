using event_management_edu.Models;
using event_management_edu.Services.Interfaces;

namespace event_management_edu.Services;

public class EventsService : IEventsService
{
    private static Dictionary<int, Event> Events { get; } = [];

    public List<Event> GetEvents()
    {
        return [.. Events.Select(x => x.Value)];
    }

    public Event? GetEvent(int id)
    {
        return Events.GetValueOrDefault(id, null);
    }

    public Event AddEvent(Event newEvent)
    {
        var id = Events.Count;
        return AddEvent(id, newEvent.Title, newEvent.Description, newEvent.StartAt, newEvent.EndAt);
    }

    private Event AddEvent(int id, string title, string? description, DateTime startAt, DateTime endAt)
    {
        var addedEvent = new Event(id, title, description, startAt, endAt);
        Events[id] = addedEvent;

        return addedEvent;
    }

    public Event? ChangeEvent(int id, Event newEvent)
    {
        if (!Events.TryGetValue(id, out _))
            return null;

        var changedEvent = new Event(id, newEvent.Title, newEvent.Description, newEvent.StartAt, newEvent.EndAt);
        Events[id] = changedEvent;
        return changedEvent;
    }

    public bool RemoveEvent(int id)
    {
        if (Events.TryGetValue(id, out var _))
        {
            Events.Remove(id);
            return true;
        }

        return false;
    }
}
