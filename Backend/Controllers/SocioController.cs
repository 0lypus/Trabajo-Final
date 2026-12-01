using Gimnasio.Business;
using Gimnasio.Business.DTOs;
using Gimnasio.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Gimnasio.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SocioController : ControllerBase
    {
        private readonly ILogger<SocioController> _logger;
        private readonly SocioService _service;

        public SocioController(SocioService service, ILogger<SocioController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var socios = await _service.GetAllAsync();
                return Ok(socios);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener los socios");
                return StatusCode(500, new { error = "Error interno del servidor." });
            }
        }

        [HttpGet("vencidos")]
        public async Task<IActionResult> GetVencidos()
        {
            try
            {
                var socios = await _service.GetVencidosAsync();
                return Ok(socios);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener los socios vencidos");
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

                var socio = await _service.GetByIdAsync(id);
                return Ok(socio);
            }
            catch (EntidadNoEncontradaException ex)
            {
                _logger.LogWarning(ex, "No se encontró el socio {Id}", id);
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el socio por ID");
                return StatusCode(500, new { error = "Error interno del servidor." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(PostRequestSocio socio)
        {
            try
            {
                if (socio == null)
                {
                    return BadRequest(new { error = "Debe enviar los datos del socio." });
                }

                var creado = await _service.AddSocioAsync(socio);
                return CreatedAtAction("GetById", new { id = creado.Id }, creado);
            }
            catch (ValidacionException ex)
            {
                _logger.LogWarning(ex, "Error de validación al crear un socio");
                return BadRequest(new { error = ex.Message });
            }
            catch (ReglaNegocioException ex)
            {
                _logger.LogWarning(ex, "Regla de negocio al crear un socio");
                return Conflict(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el socio");
                return StatusCode(500, new { error = "Error interno del servidor." });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PutRequestSocio socio)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { error = "El id debe ser mayor a cero." });
                }

                if (socio == null)
                {
                    return BadRequest(new { error = "Debe enviar los datos del socio." });
                }

                await _service.UpdateAsync(id, socio);
                return NoContent();
            }
            catch (ValidacionException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar el socio {Id}", id);
                return BadRequest(new { error = ex.Message });
            }
            catch (EntidadNoEncontradaException ex)
            {
                _logger.LogWarning(ex, "No se encontró el socio {Id}", id);
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el socio {Id}", id);
                return StatusCode(500, new { error = "Error interno del servidor." });
            }
        }

        [HttpPost("{id}/renovar")]
        public async Task<IActionResult> Renovar(int id, PostRequestRenovacion renovacion)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { error = "El id debe ser mayor a cero." });
                }

                if (renovacion == null)
                {
                    return BadRequest(new { error = "La nueva fecha de vencimiento es obligatoria." });
                }

                await _service.RenovarAsync(id, renovacion.NuevaFechaVencimiento);
                return NoContent();
            }
            catch (ValidacionException ex)
            {
                _logger.LogWarning(ex, "Error de validación al renovar el socio {Id}", id);
                return BadRequest(new { error = ex.Message });
            }
            catch (EntidadNoEncontradaException ex)
            {
                _logger.LogWarning(ex, "No se encontró el socio {Id}", id);
                return NotFound(new { error = ex.Message });
            }
            catch (ReglaNegocioException ex)
            {
                _logger.LogWarning(ex, "Regla de negocio al renovar el socio {Id}", id);
                return Conflict(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al renovar el socio {Id}", id);
                return StatusCode(500, new { error = "Error interno del servidor." });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { error = "El id debe ser mayor a cero." });
                }

                await _service.DeleteAsync(id);
                return NoContent();
            }
            catch (EntidadNoEncontradaException ex)
            {
                _logger.LogWarning(ex, "No se encontró el socio {Id}", id);
                return NotFound(new { error = ex.Message });
            }
            catch (ReglaNegocioException ex)
            {
                _logger.LogWarning(ex, "Regla de negocio al eliminar el socio {Id}", id);
                return Conflict(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el socio {Id}", id);
                return StatusCode(500, new { error = "Error interno del servidor." });
            }
        }
    }
}
