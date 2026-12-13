using event_management_edu.Models;
using event_management_edu.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace event_management_edu.Controllers;

[ApiController]
[Route("[controller]")]
public class EventsController(IEventsService eventBindingService) : ControllerBase
{
    [HttpGet]
    public IActionResult GetEvents()
    {
        return Ok(eventBindingService.GetEvents());
    }

    [HttpGet("{id}")]
    public IActionResult GetEvent(int id)
    {
        var curEvent = eventBindingService.GetEvent(id);
        if (curEvent == null)
        {
            return NotFound($"Событие с ID {id} не найдено");
        }

        return Ok(curEvent);
    }

    [HttpPost]
    public IActionResult AddEvent([FromBody] Event newEvent)
    {
        var addedEvent = eventBindingService.AddEvent(newEvent);

        return CreatedAtAction(nameof(GetEvent), new { id = addedEvent.Id }, addedEvent);
    }

    [HttpPut("{id}")]
    public IActionResult ChangeEvent(int id, [FromBody] Event newEvent)
    {
        var changedEvent = eventBindingService.ChangeEvent(id, newEvent);

        return Ok(changedEvent);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (!eventBindingService.RemoveEvent(id))
        {
            return NotFound($"Событие с ID {id} не найдено");
        }

        return NoContent();
    }
}
