using Gimnasio.Business.DTOs;
using Gimnasio.Entities;

namespace Gimnasio.Business
{
    public class InscripcionService
    {
        private readonly IInscripcionRepositorio _inscripciones;
        private readonly ISocioRepositorio _socios;
        private readonly IClaseRepositorio _clases;

        public InscripcionService(
            IInscripcionRepositorio inscripciones,
            ISocioRepositorio socios,
            IClaseRepositorio clases)
        {
            _inscripciones = inscripciones;
            _socios = socios;
            _clases = clases;
        }

        public async Task<List<GetResponseInscripcion>> GetAllAsync(int? socioId)
        {
            List<Inscripcion> inscripciones;
            if (socioId.HasValue)
            {
                inscripciones = await _inscripciones.GetBySocio(socioId.Value);
            }
            else
            {
                inscripciones = await _inscripciones.GetAll();
            }

            var inscripcionesDto = new List<GetResponseInscripcion>();
            foreach (var inscripcion in inscripciones)
            {
                var inscripcionDto = Mapear(inscripcion);
                inscripcionesDto.Add(inscripcionDto);
            }

            return inscripcionesDto;
        }

        public async Task<GetResponseInscripcion> GetByIdAsync(int id)
        {
            var inscripcionBuscada = await _inscripciones.GetById(id);

            if (inscripcionBuscada == null)
            {
                throw new EntidadNoEncontradaException("Inscripcion", id);
            }

            var inscripcionDto = Mapear(inscripcionBuscada);
            return inscripcionDto;
        }

        public async Task<GetResponseInscripcion> AddInscripcionAsync(PostRequestInscripcion dto)
        {
            var socioBuscado = await _socios.GetById(dto.SocioId);

            if (socioBuscado == null)
            {
                throw new EntidadNoEncontradaException("Socio", dto.SocioId);
            }

            var claseBuscada = await _clases.GetById(dto.ClaseId);

            if (claseBuscada == null)
            {
                throw new EntidadNoEncontradaException("Clase", dto.ClaseId);
            }

            var existentes = await _inscripciones.GetConfirmadasPorClase(claseBuscada.Id, 0);
            ValidarInscripcion(socioBuscado, claseBuscada, existentes);

            var inscripcion = new Inscripcion(socioBuscado, claseBuscada);
            await _inscripciones.AddInscripcion(inscripcion);
            await _inscripciones.SaveChanges();
            var resultado = Mapear(inscripcion);
            return resultado;
        }

        public async Task UpdateAsync(int id, PutRequestInscripcion dto)
        {
            var inscripcionBuscada = await _inscripciones.GetById(id);

            if (inscripcionBuscada == null)
            {
                throw new EntidadNoEncontradaException("Inscripcion", id);
            }

            if (dto.Estado == (int)EstadoInscripcion.Cancelada)
            {
                inscripcionBuscada.Cancelar();
            }
            else
            {
                var socioBuscado = await _socios.GetById(inscripcionBuscada.SocioId);

                if (socioBuscado == null)
                {
                    throw new EntidadNoEncontradaException("Socio", inscripcionBuscada.SocioId);
                }

                var claseBuscada = await _clases.GetById(inscripcionBuscada.ClaseId);

                if (claseBuscada == null)
                {
                    throw new EntidadNoEncontradaException("Clase", inscripcionBuscada.ClaseId);
                }

                var existentes = await _inscripciones.GetConfirmadasPorClase(claseBuscada.Id, id);
                ValidarInscripcion(socioBuscado, claseBuscada, existentes);
                inscripcionBuscada.Confirmar();
            }

            await _inscripciones.SaveChanges();
        }

        public async Task DeleteAsync(int id)
        {
            var inscripcionBuscada = await _inscripciones.GetById(id);

            if (inscripcionBuscada == null)
            {
                throw new EntidadNoEncontradaException("Inscripcion", id);
            }

            await _inscripciones.DeleteInscripcion(inscripcionBuscada);
            await _inscripciones.SaveChanges();
        }

        private static void ValidarInscripcion(
            Socio socio, Clase clase, List<Inscripcion> existentes)
        {
            if (!socio.EstaAlDia(DateTime.Today))
            {
                throw new ReglaNegocioException(
                    $"El socio {socio.ObtenerIdentificacion()} no puede inscribirse: " +
                    $"su membresía venció el {socio.FechaVencimiento:yyyy-MM-dd}.");
            }

            if (existentes.Count >= clase.CupoMaximo)
            {
                throw new ReglaNegocioException(
                    $"La clase '{clase.Nombre}' está completa " +
                    $"({existentes.Count}/{clase.CupoMaximo} cupos ocupados).");
            }

            if (existentes.Any(i => i.SocioId == socio.Id))
            {
                throw new ReglaNegocioException(
                    $"El socio {socio.ObtenerIdentificacion()} ya está inscripto en la clase '{clase.Nombre}'.");
            }
        }

        private static GetResponseInscripcion Mapear(Inscripcion inscripcion)
        {
            string socioNombre;
            if (inscripcion.Socio == null)
            {
                socioNombre = "Socio eliminado";
            }
            else
            {
                socioNombre = inscripcion.Socio.NombreCompleto;
            }

            string claseNombre;
            if (inscripcion.Clase == null)
            {
                claseNombre = "Clase eliminada";
            }
            else
            {
                claseNombre = inscripcion.Clase.Nombre;
            }

            var estadoId = (int)inscripcion.Estado;
            var estado = inscripcion.Estado.ToString();
            var inscripcionDto = new GetResponseInscripcion
            {
                Id = inscripcion.Id,
                SocioId = inscripcion.SocioId,
                SocioNombre = socioNombre,
                ClaseId = inscripcion.ClaseId,
                ClaseNombre = claseNombre,
                FechaInscripcion = inscripcion.FechaInscripcion,
                EstadoId = estadoId,
                Estado = estado
            };
            return inscripcionDto;
        }
    }
}
