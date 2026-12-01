using Gimnasio.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gimnasio.Data
{
    public class ProfesorRepositorio : IProfesorRepositorio
    {
        private readonly AppDbContext _context;

        public ProfesorRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Profesor>> GetAll()
        {
            var profesores = await _context.Profesores.ToListAsync();
            return profesores;
        }

        public async Task<Profesor> GetById(int id)
        {
            var profesorBuscado = await _context.Profesores.FirstOrDefaultAsync(p => p.Id == id);
            return profesorBuscado;
        }
    }
}
