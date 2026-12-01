using Gimnasio.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gimnasio.Data
{
    public class SocioRepositorio : ISocioRepositorio
    {
        private readonly AppDbContext _context;

        public SocioRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Socio>> GetAll()
        {
            var socios = await _context.Socios.ToListAsync();
            return socios;
        }

        public async Task<Socio> GetById(int id)
        {
            var socioBuscado = await _context.Socios.FirstOrDefaultAsync(s => s.Id == id);
            return socioBuscado;
        }

        public async Task<List<Socio>> GetVencidos(DateTime fecha)
        {
            var socios = await _context.Socios
                .Where(s => s.FechaVencimiento < fecha)
                .ToListAsync();
            return socios;
        }

        public async Task<bool> ExisteNumeroSocio(string numeroSocio)
        {
            var existe = await _context.Socios.AnyAsync(s => s.NumeroSocio == numeroSocio);
            return existe;
        }

        public async Task AddSocio(Socio socio)
        {
            await _context.Socios.AddAsync(socio);
        }

        public Task DeleteSocio(Socio socio)
        {
            _context.Socios.Remove(socio);
            return Task.CompletedTask;
        }

        public async Task SaveChanges()
        {
            await _context.SaveChangesAsync();
        }
    }
}
