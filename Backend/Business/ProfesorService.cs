using Gimnasio.Business.DTOs;
using Gimnasio.Entities;

namespace Gimnasio.Business
{
    public class ProfesorService
    {
        private readonly IProfesorRepositorio _profesores;

        public ProfesorService(IProfesorRepositorio profesores)
        {
            _profesores = profesores;
        }

        public async Task<List<GetResponseProfesor>> GetAllAsync()
        {
            var profesores = await _profesores.GetAll();
            var profesoresDto = new List<GetResponseProfesor>();

            foreach (var profesor in profesores)
            {
                var profesorDto = Mapear(profesor);
                profesoresDto.Add(profesorDto);
            }

            return profesoresDto;
        }

        public async Task<GetResponseProfesor> GetByIdAsync(int id)
        {
            var profesorBuscado = await _profesores.GetById(id);

            if (profesorBuscado == null)
            {
                throw new EntidadNoEncontradaException("Profesor", id);
            }

            var profesorDto = Mapear(profesorBuscado);
            return profesorDto;
        }

        private static GetResponseProfesor Mapear(Profesor profesor)
        {
            var nombreCompleto = profesor.NombreCompleto;
            var identificacion = profesor.ObtenerIdentificacion();
            var profesorDto = new GetResponseProfesor
            {
                Id = profesor.Id,
                Nombre = profesor.Nombre,
                Apellido = profesor.Apellido,
                NombreCompleto = nombreCompleto,
                Especialidad = profesor.Especialidad,
                Email = profesor.Email,
                Telefono = profesor.Telefono,
                Identificacion = identificacion
            };
            return profesorDto;
        }
    }
}
