using Gimnasio.Business;
using Gimnasio.Business.DTOs;
using Gimnasio.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Gimnasio.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class InscripcionController : ControllerBase
    {
        private readonly ILogger<InscripcionController> _logger;
        private readonly InscripcionService _service;

        public InscripcionController(InscripcionService service, ILogger<InscripcionController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int? socioId)
        {
            try
            {
                if (socioId.HasValue)
                {
                    if (socioId.Value <= 0)
                    {
                        return BadRequest(new { error = "El id del socio debe ser mayor a cero." });
                    }
                }

                var inscripciones = await _service.GetAllAsync(socioId);
                return Ok(inscripciones);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener las inscripciones");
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

                var inscripcion = await _service.GetByIdAsync(id);
                return Ok(inscripcion);
            }
            catch (EntidadNoEncontradaException ex)
            {
                _logger.LogWarning(ex, "No se encontró la inscripción {Id}", id);
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la inscripción por ID");
                return StatusCode(500, new { error = "Error interno del servidor." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(PostRequestInscripcion inscripcion)
        {
            try
            {
                if (inscripcion == null)
                {
                    return BadRequest(new { error = "Debe enviar los datos de la inscripción." });
                }

                var creada = await _service.AddInscripcionAsync(inscripcion);
                return CreatedAtAction("GetById", new { id = creada.Id }, creada);
            }
            catch (ValidacionException ex)
            {
                _logger.LogWarning(ex, "Error de validación al crear una inscripción");
                return BadRequest(new { error = ex.Message });
            }
            catch (EntidadNoEncontradaException ex)
            {
                _logger.LogWarning(ex, "No se encontró el socio o la clase al crear una inscripción");
                return NotFound(new { error = ex.Message });
            }
            catch (ReglaNegocioException ex)
            {
                _logger.LogWarning(ex, "Regla de negocio al crear una inscripción");
                return Conflict(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear la inscripción");
                return StatusCode(500, new { error = "Error interno del servidor." });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PutRequestInscripcion inscripcion)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { error = "El id debe ser mayor a cero." });
                }

                if (inscripcion == null)
                {
                    return BadRequest(new { error = "Debe enviar el estado de la inscripción." });
                }

                await _service.UpdateAsync(id, inscripcion);
                return NoContent();
            }
            catch (ValidacionException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar la inscripción {Id}", id);
                return BadRequest(new { error = ex.Message });
            }
            catch (EntidadNoEncontradaException ex)
            {
                _logger.LogWarning(ex, "No se encontró la inscripción {Id}", id);
                return NotFound(new { error = ex.Message });
            }
            catch (ReglaNegocioException ex)
            {
                _logger.LogWarning(ex, "Regla de negocio al actualizar la inscripción {Id}", id);
                return Conflict(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar la inscripción {Id}", id);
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
                _logger.LogWarning(ex, "No se encontró la inscripción {Id}", id);
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar la inscripción {Id}", id);
                return StatusCode(500, new { error = "Error interno del servidor." });
            }
        }
    }
}
