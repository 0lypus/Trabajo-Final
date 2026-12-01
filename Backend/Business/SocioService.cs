using Gimnasio.Business.DTOs;
using Gimnasio.Entities;

namespace Gimnasio.Business
{
    public class SocioService
    {
        private readonly ISocioRepositorio _socios;
        private readonly IInscripcionRepositorio _inscripciones;

        public SocioService(ISocioRepositorio socios, IInscripcionRepositorio inscripciones)
        {
            _socios = socios;
            _inscripciones = inscripciones;
        }

        public async Task<List<GetResponseSocio>> GetAllAsync()
        {
            var socios = await _socios.GetAll();
            var sociosDto = new List<GetResponseSocio>();

            foreach (var socio in socios)
            {
                var socioDto = Mapear(socio);
                sociosDto.Add(socioDto);
            }

            return sociosDto;
        }

        public async Task<GetResponseSocio> GetByIdAsync(int id)
        {
            var socioBuscado = await _socios.GetById(id);

            if (socioBuscado == null)
            {
                throw new EntidadNoEncontradaException("Socio", id);
            }

            var socioDto = Mapear(socioBuscado);
            return socioDto;
        }

        public async Task<GetResponseSocio> AddSocioAsync(PostRequestSocio dto)
        {
            var numero = dto.NumeroSocio.Trim();
            var existe = await _socios.ExisteNumeroSocio(numero);

            if (existe)
            {
                throw new ReglaNegocioException($"Ya existe un socio con el número {numero}.");
            }

            var socio = new Socio(
                dto.Nombre,
                dto.Apellido,
                dto.Email,
                dto.Telefono,
                numero,
                dto.FechaVencimiento);

            await _socios.AddSocio(socio);
            await _socios.SaveChanges();
            var resultado = Mapear(socio);
            return resultado;
        }

        public async Task UpdateAsync(int id, PutRequestSocio dto)
        {
            var socioBuscado = await _socios.GetById(id);

            if (socioBuscado == null)
            {
                throw new EntidadNoEncontradaException("Socio", id);
            }

            socioBuscado.ActualizarDatos(dto.Nombre, dto.Apellido, dto.Email, dto.Telefono);
            await _socios.SaveChanges();
        }

        public async Task RenovarAsync(int id, DateTime nuevaFecha)
        {
            var socioBuscado = await _socios.GetById(id);

            if (socioBuscado == null)
            {
                throw new EntidadNoEncontradaException("Socio", id);
            }

            socioBuscado.Renovar(nuevaFecha);
            await _socios.SaveChanges();
        }

        public async Task DeleteAsync(int id)
        {
            var socioBuscado = await _socios.GetById(id);

            if (socioBuscado == null)
            {
                throw new EntidadNoEncontradaException("Socio", id);
            }

            var inscripciones = await _inscripciones.ContarPorSocio(id);

            if (inscripciones > 0)
            {
                throw new ReglaNegocioException(
                    $"No se puede eliminar el socio {socioBuscado.NumeroSocio} porque tiene {inscripciones} inscripción(es) registrada(s).");
            }

            await _socios.DeleteSocio(socioBuscado);
            await _socios.SaveChanges();
        }

        public async Task<List<GetResponseSocio>> GetVencidosAsync()
        {
            var socios = await _socios.GetVencidos(DateTime.Today);
            var sociosDto = new List<GetResponseSocio>();

            foreach (var socio in socios)
            {
                var socioDto = Mapear(socio);
                sociosDto.Add(socioDto);
            }

            return sociosDto;
        }

        private static GetResponseSocio Mapear(Socio socio)
        {
            var nombreCompleto = socio.NombreCompleto;
            var alDia = socio.EstaAlDia(DateTime.Today);
            var socioDto = new GetResponseSocio
            {
                Id = socio.Id,
                NumeroSocio = socio.NumeroSocio,
                Nombre = socio.Nombre,
                Apellido = socio.Apellido,
                NombreCompleto = nombreCompleto,
                Email = socio.Email,
                Telefono = socio.Telefono,
                FechaVencimiento = socio.FechaVencimiento,
                AlDia = alDia
            };
            return socioDto;
        }
    }
}
