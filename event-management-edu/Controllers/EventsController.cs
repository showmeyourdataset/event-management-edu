using event_management_edu.Models;
using event_management_edu.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace event_management_edu.Controllers;

/// <summary>
/// Контроллер мероприятий
/// </summary>
/// <param name="eventsService">Сервис мероприятий</param>
[ApiController]
[Route("events")]
public class EventsController(IEventsService eventsService) : ControllerBase
{
    /// <summary>
    /// Получить список всех мероприятий
    /// </summary>
    /// <returns>Список мероприятий, обёрнутый в <see cref="ApiResult{T}"/></returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResult<List<Event>>), StatusCodes.Status200OK)]
    public IActionResult GetEvents()
    {
        return Ok(ApiResults.Ok(eventsService.GetEvents()));
    }

    /// <summary>
    /// Получить мероприятие по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор мероприятия</param>
    /// <returns>Найденное мероприятие или 404, если мероприятия нет</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResult<Event>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
    public IActionResult GetEvent(int id)
    {
        var curEvent = eventsService.GetEvent(id);
        if (curEvent == null)
        {
            return NotFound(ApiResults.Fail(HttpStatusCode.NotFound, $"Событие с ID {id} не найдено"));
        }

        return Ok(ApiResults.Ok(curEvent));
    }

    /// <summary>
    /// Создать мероприятие
    /// </summary>
    /// <param name="request">Данные нового мероприятия</param>
    /// <returns>Созданное мероприятие, 201 и заголовок Location</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResult<Event>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResult<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    public IActionResult AddEvent([FromBody] EventRequest request)
    {
        var addedEvent = eventsService.AddEvent(request.ToEvent(0));

        return CreatedAtAction(nameof(GetEvent), new { id = addedEvent.Id }, ApiResults.Created(addedEvent));
    }

    /// <summary>
    /// Изменить существующее мероприятие
    /// </summary>
    /// <param name="id">Идентификатор мероприятия</param>
    /// <param name="request">Новые данные мероприятия</param>
    /// <returns>Изменённое мероприятие или 404, если мероприятия нет</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResult<Event>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResult<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
    public IActionResult ChangeEvent(int id, [FromBody] EventRequest request)
    {
        var changedEvent = eventsService.ChangeEvent(id, request.ToEvent(id));

        if (changedEvent is null)
        {
            return NotFound(ApiResults.Fail(HttpStatusCode.NotFound, $"Событие с ID {id} не найдено"));
        }

        return Ok(ApiResults.Ok(changedEvent));
    }

    /// <summary>
    /// Удалить мероприятие
    /// </summary>
    /// <param name="id">Идентификатор мероприятия</param>
    /// <returns>204 без тела при успехе или 404, если мероприятия нет</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
    public IActionResult DeleteEvent(int id)
    {
        if (!eventsService.RemoveEvent(id))
        {
            return NotFound(ApiResults.Fail(HttpStatusCode.NotFound, $"Событие с ID {id} не найдено"));
        }

        return NoContent();
    }
}
