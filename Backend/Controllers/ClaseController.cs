using Gimnasio.Business;
using Gimnasio.Business.DTOs;
using Gimnasio.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Gimnasio.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ClaseController : ControllerBase
    {
        private readonly ILogger<ClaseController> _logger;
        private readonly ClaseService _service;

        public ClaseController(ClaseService service, ILogger<ClaseController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var clases = await _service.GetAllAsync();
                return Ok(clases);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener las clases");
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

                var clase = await _service.GetByIdAsync(id);
                return Ok(clase);
            }
            catch (EntidadNoEncontradaException ex)
            {
                _logger.LogWarning(ex, "No se encontró la clase {Id}", id);
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la clase por ID");
                return StatusCode(500, new { error = "Error interno del servidor." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(PostRequestClase clase)
        {
            try
            {
                if (clase == null)
                {
                    return BadRequest(new { error = "Debe enviar los datos de la clase." });
                }

                var creada = await _service.AddClaseAsync(clase);
                return CreatedAtAction("GetById", new { id = creada.Id }, creada);
            }
            catch (ValidacionException ex)
            {
                _logger.LogWarning(ex, "Error de validación al crear una clase");
                return BadRequest(new { error = ex.Message });
            }
            catch (EntidadNoEncontradaException ex)
            {
                _logger.LogWarning(ex, "No se encontró el profesor al crear una clase");
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear la clase");
                return StatusCode(500, new { error = "Error interno del servidor." });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PostRequestClase clase)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { error = "El id debe ser mayor a cero." });
                }

                if (clase == null)
                {
                    return BadRequest(new { error = "Debe enviar los datos de la clase." });
                }

                await _service.UpdateAsync(id, clase);
                return NoContent();
            }
            catch (ValidacionException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar la clase {Id}", id);
                return BadRequest(new { error = ex.Message });
            }
            catch (EntidadNoEncontradaException ex)
            {
                _logger.LogWarning(ex, "No se encontró la clase o el profesor {Id}", id);
                return NotFound(new { error = ex.Message });
            }
            catch (ReglaNegocioException ex)
            {
                _logger.LogWarning(ex, "Regla de negocio al actualizar la clase {Id}", id);
                return Conflict(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar la clase {Id}", id);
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
                _logger.LogWarning(ex, "No se encontró la clase {Id}", id);
                return NotFound(new { error = ex.Message });
            }
            catch (ReglaNegocioException ex)
            {
                _logger.LogWarning(ex, "Regla de negocio al eliminar la clase {Id}", id);
                return Conflict(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar la clase {Id}", id);
                return StatusCode(500, new { error = "Error interno del servidor." });
            }
        }
    }
}
