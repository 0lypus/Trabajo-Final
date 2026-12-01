using Gimnasio.Business.DTOs;
using Gimnasio.Entities;

namespace Gimnasio.Business
{
    public class ClaseService
    {
        private readonly IClaseRepositorio _clases;
        private readonly IProfesorRepositorio _profesores;
        private readonly IInscripcionRepositorio _inscripciones;

        public ClaseService(
            IClaseRepositorio clases,
            IProfesorRepositorio profesores,
            IInscripcionRepositorio inscripciones)
        {
            _clases = clases;
            _profesores = profesores;
            _inscripciones = inscripciones;
        }

        public async Task<List<GetResponseClase>> GetAllAsync()
        {
            var clases = await _clases.GetAll();
            var inscripciones = await _inscripciones.GetConfirmadas();

            var inscritosPorClase = new Dictionary<int, int>();
            foreach (var inscripcion in inscripciones)
            {
                if (inscritosPorClase.ContainsKey(inscripcion.ClaseId))
                {
                    inscritosPorClase[inscripcion.ClaseId] = inscritosPorClase[inscripcion.ClaseId] + 1;
                }
                else
                {
                    inscritosPorClase.Add(inscripcion.ClaseId, 1);
                }
            }

            var clasesDto = new List<GetResponseClase>();
            foreach (var clase in clases)
            {
                var inscritos = 0;
                if (inscritosPorClase.ContainsKey(clase.Id))
                {
                    inscritos = inscritosPorClase[clase.Id];
                }

                var claseDto = Mapear(clase, inscritos);
                clasesDto.Add(claseDto);
            }

            return clasesDto;
        }

        public async Task<GetResponseClase> GetByIdAsync(int id)
        {
            var claseBuscada = await _clases.GetById(id);

            if (claseBuscada == null)
            {
                throw new EntidadNoEncontradaException("Clase", id);
            }

            var inscritos = await _inscripciones.ContarConfirmadasPorClase(id);
            var claseDto = Mapear(claseBuscada, inscritos);
            return claseDto;
        }

        public async Task<GetResponseClase> AddClaseAsync(PostRequestClase dto)
        {
            var profesorBuscado = await _profesores.GetById(dto.ProfesorId);

            if (profesorBuscado == null)
            {
                throw new EntidadNoEncontradaException("Profesor", dto.ProfesorId);
            }

            var clase = new Clase(
                dto.Nombre,
                dto.Descripcion,
                dto.FechaHora,
                dto.DuracionMinutos,
                dto.CupoMaximo,
                profesorBuscado);

            await _clases.AddClase(clase);
            await _clases.SaveChanges();
            var resultado = Mapear(clase, 0);
            return resultado;
        }

        public async Task UpdateAsync(int id, PostRequestClase dto)
        {
            var claseBuscada = await _clases.GetById(id);

            if (claseBuscada == null)
            {
                throw new EntidadNoEncontradaException("Clase", id);
            }

            var profesorBuscado = await _profesores.GetById(dto.ProfesorId);

            if (profesorBuscado == null)
            {
                throw new EntidadNoEncontradaException("Profesor", dto.ProfesorId);
            }

            var inscritos = await _inscripciones.ContarConfirmadasPorClase(id);

            if (dto.CupoMaximo < inscritos)
            {
                throw new ReglaNegocioException(
                    $"El cupo no puede ser menor a las {inscritos} inscripción(es) confirmada(s).");
            }

            claseBuscada.Actualizar(
                dto.Nombre,
                dto.Descripcion,
                dto.FechaHora,
                dto.DuracionMinutos,
                dto.CupoMaximo,
                profesorBuscado);
            await _clases.SaveChanges();
        }

        public async Task DeleteAsync(int id)
        {
            var claseBuscada = await _clases.GetById(id);

            if (claseBuscada == null)
            {
                throw new EntidadNoEncontradaException("Clase", id);
            }

            var inscripciones = await _inscripciones.ContarPorClase(id);

            if (inscripciones > 0)
            {
                throw new ReglaNegocioException(
                    $"No se puede eliminar la clase '{claseBuscada.Nombre}' porque tiene {inscripciones} inscripción(es) registrada(s).");
            }

            await _clases.DeleteClase(claseBuscada);
            await _clases.SaveChanges();
        }

        private static GetResponseClase Mapear(Clase clase, int inscritos)
        {
            string profesorNombre;
            if (clase.Profesor == null)
            {
                profesorNombre = "Sin asignar";
            }
            else
            {
                profesorNombre = clase.Profesor.NombreCompleto;
            }

            var claseDto = new GetResponseClase
            {
                Id = clase.Id,
                Nombre = clase.Nombre,
                Descripcion = clase.Descripcion,
                FechaHora = clase.FechaHora,
                DuracionMinutos = clase.DuracionMinutos,
                CupoMaximo = clase.CupoMaximo,
                ProfesorId = clase.ProfesorId,
                ProfesorNombre = profesorNombre,
                Inscritos = inscritos,
                CuposDisponibles = clase.CuposDisponibles(inscritos)
            };
            return claseDto;
        }
    }
}
