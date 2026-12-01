using Gimnasio.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gimnasio.Data
{
    public class ClaseRepositorio : IClaseRepositorio
    {
        private readonly AppDbContext _context;

        public ClaseRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Clase>> GetAll()
        {
            var clases = await _context.Clases
                .Include(c => c.Profesor)
                .ToListAsync();
            return clases;
        }

        public async Task<Clase> GetById(int id)
        {
            var claseBuscada = await _context.Clases
                .Include(c => c.Profesor)
                .FirstOrDefaultAsync(c => c.Id == id);
            return claseBuscada;
        }

        public async Task AddClase(Clase clase)
        {
            await _context.Clases.AddAsync(clase);
        }

        public Task DeleteClase(Clase clase)
        {
            _context.Clases.Remove(clase);
            return Task.CompletedTask;
        }

        public async Task SaveChanges()
        {
            await _context.SaveChangesAsync();
        }
    }
}
