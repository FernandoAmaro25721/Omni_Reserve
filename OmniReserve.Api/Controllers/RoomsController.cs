using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OmniReserve.Application.Rooms.Commands.CreateRoom;
using OmniReserve.Application.Rooms.Queries.GetAllRooms;
using OmniReserve.Application.Rooms.Queries.GetRoomById;
using OmniReserve.Domain.Entities;

namespace OmniReserve.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("GlobalLimit")]
public class RoomsController : ControllerBase
{
    private readonly ISender _sender;

    public RoomsController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Obtiene la lista completa de habitaciones del hotel.
    /// </summary>
    /// <returns>Una lista de habitaciones registradas en el sistema.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<Room>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> GetRooms(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAllRoomsQuery(), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Registra una nueva habitación en el sistema.
    /// </summary>
    /// <param name="command">Datos de la habitación a registrar (número, tipo y precio por noche).</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <returns>El identificador único de la habitación recién creada.</returns>
    /// <remarks>
    /// Ejemplo de cuerpo (body):
    ///
    ///     POST /api/rooms
    ///     {
    ///        "roomNumber": "202",
    ///        "type": 2,
    ///        "pricePerNight": 250.0
    ///     }
    ///
    /// </remarks>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateRoom([FromBody] CreateRoomCommand command, CancellationToken cancellationToken)
    {
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetRooms), new { id }, id);
    }
}