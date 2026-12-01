namespace Gimnasio.Entities
{
    public interface ISocioRepositorio
    {
        Task<List<Socio>> GetAll();
        Task<Socio> GetById(int id);
        Task<List<Socio>> GetVencidos(DateTime fecha);
        Task<bool> ExisteNumeroSocio(string numeroSocio);
        Task AddSocio(Socio socio);
        Task DeleteSocio(Socio socio);
        Task SaveChanges();
    }
}
