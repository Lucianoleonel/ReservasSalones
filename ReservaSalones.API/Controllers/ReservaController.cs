using Microsoft.AspNetCore.Mvc;
using ReservaSalones.Application.DTOs;
using ReservaSalones.Application.Interfaces;

namespace ReservaSalones.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservaController : ControllerBase
{
    private readonly IReservaService _reservaService;
    private ILogger<ReservaController> _logger;

    public ReservaController(IReservaService reservaService, ILogger<ReservaController> logger)
    {
        _reservaService = reservaService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> CrearReserva([FromBody] ReservaCreateDto dto)
    {
        try
        {
            var result = await _reservaService.CrearReservaAsync(dto);
            if (result.IsSuccess)
                return CreatedAtAction(nameof(ListarReservasPorFecha), new { fecha = dto.Fecha }, result.Value);

            return BadRequest(result.Error);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear reserva");
            return StatusCode(500, "Ocurrió un error inesperado en el servidor.");
        }
    }

    [HttpGet("{fecha}")]
    public async Task<IActionResult> ListarReservasPorFecha(DateTime fecha)
    {
        try
        {
            var reservas = await _reservaService.ListarReservasPorFechaAsync(fecha);
            if (reservas == null || !reservas.Any())
                return NotFound($"No se encontraron reservas para la fecha {fecha:yyyy-MM-dd}.");

            return Ok(reservas);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener las reservas por fecha");
            return StatusCode(500, "Ocurrió un error inesperado en el servidor.");
        }
    }
}