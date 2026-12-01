namespace Gimnasio.Entities
{
    public interface IProfesorRepositorio
    {
        Task<List<Profesor>> GetAll();
        Task<Profesor> GetById(int id);
    }
}
