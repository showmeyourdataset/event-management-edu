using event_management_edu.Models;

namespace event_management_edu.Services.Interfaces;

public interface IEventsService
{
    List<Event> GetEvents();

    Event? GetEvent(int id);

    Event AddEvent(Event newEvent);

    Event? ChangeEvent(int id, Event newEvent);

    bool RemoveEvent(int id);
}
