namespace Gimnasio.Entities
{
    public interface IClaseRepositorio
    {
        Task<List<Clase>> GetAll();
        Task<Clase> GetById(int id);
        Task AddClase(Clase clase);
        Task DeleteClase(Clase clase);
        Task SaveChanges();
    }
}
