using Gimnasio.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gimnasio.Data
{
    public class InscripcionRepositorio : IInscripcionRepositorio
    {
        private readonly AppDbContext _context;

        public InscripcionRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Inscripcion>> GetAll()
        {
            var inscripciones = await _context.Inscripciones
                .Include(i => i.Socio)
                .Include(i => i.Clase)
                .ToListAsync();
            return inscripciones;
        }

        public async Task<Inscripcion> GetById(int id)
        {
            var inscripcionBuscada = await _context.Inscripciones
                .Include(i => i.Socio)
                .Include(i => i.Clase)
                .FirstOrDefaultAsync(i => i.Id == id);
            return inscripcionBuscada;
        }

        public async Task<List<Inscripcion>> GetBySocio(int socioId)
        {
            var inscripciones = await _context.Inscripciones
                .Include(i => i.Socio)
                .Include(i => i.Clase)
                .Where(i => i.SocioId == socioId)
                .ToListAsync();
            return inscripciones;
        }

        public async Task<List<Inscripcion>> GetConfirmadas()
        {
            var inscripciones = await _context.Inscripciones
                .Where(i => i.Estado == EstadoInscripcion.Confirmada)
                .ToListAsync();
            return inscripciones;
        }

        public async Task<List<Inscripcion>> GetConfirmadasPorClase(
            int claseId, int inscripcionIdExcluir)
        {
            var consulta = _context.Inscripciones
                .Where(i => i.ClaseId == claseId && i.Estado == EstadoInscripcion.Confirmada);

            if (inscripcionIdExcluir > 0)
            {
                consulta = consulta.Where(i => i.Id != inscripcionIdExcluir);
            }

            var inscripciones = await consulta.ToListAsync();
            return inscripciones;
        }

        public async Task<int> ContarPorSocio(int socioId)
        {
            var cantidad = await _context.Inscripciones.CountAsync(i => i.SocioId == socioId);
            return cantidad;
        }

        public async Task<int> ContarPorClase(int claseId)
        {
            var cantidad = await _context.Inscripciones.CountAsync(i => i.ClaseId == claseId);
            return cantidad;
        }

        public async Task<int> ContarConfirmadasPorClase(int claseId)
        {
            var cantidad = await _context.Inscripciones.CountAsync(
                i => i.ClaseId == claseId && i.Estado == EstadoInscripcion.Confirmada);
            return cantidad;
        }

        public async Task AddInscripcion(Inscripcion inscripcion)
        {
            await _context.Inscripciones.AddAsync(inscripcion);
        }

        public Task DeleteInscripcion(Inscripcion inscripcion)
        {
            _context.Inscripciones.Remove(inscripcion);
            return Task.CompletedTask;
        }

        public async Task SaveChanges()
        {
            await _context.SaveChangesAsync();
        }
    }
}
