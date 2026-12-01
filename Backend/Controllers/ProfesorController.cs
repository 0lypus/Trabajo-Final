using Gimnasio.Business;
using Gimnasio.Business.DTOs;
using Gimnasio.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Gimnasio.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProfesorController : ControllerBase
    {
        private readonly ILogger<ProfesorController> _logger;
        private readonly ProfesorService _service;

        public ProfesorController(ProfesorService service, ILogger<ProfesorController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var profesores = await _service.GetAllAsync();
                return Ok(profesores);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener los profesores");
                return StatusCode(500, new { error = "Error interno del servidor." });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { error = "El id debe ser mayor a cero." });
                }

                var profesor = await _service.GetByIdAsync(id);
                return Ok(profesor);
            }
            catch (EntidadNoEncontradaException ex)
            {
                _logger.LogWarning(ex, "No se encontró el profesor {Id}", id);
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el profesor por ID");
                return StatusCode(500, new { error = "Error interno del servidor." });
            }
        }
    }
}
