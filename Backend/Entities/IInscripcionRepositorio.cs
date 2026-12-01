namespace Gimnasio.Entities
{
    public interface IInscripcionRepositorio
    {
        Task<List<Inscripcion>> GetAll();
        Task<Inscripcion> GetById(int id);
        Task<List<Inscripcion>> GetBySocio(int socioId);
        Task<List<Inscripcion>> GetConfirmadas();
        Task<List<Inscripcion>> GetConfirmadasPorClase(int claseId, int inscripcionIdExcluir);
        Task<int> ContarPorSocio(int socioId);
        Task<int> ContarPorClase(int claseId);
        Task<int> ContarConfirmadasPorClase(int claseId);
        Task AddInscripcion(Inscripcion inscripcion);
        Task DeleteInscripcion(Inscripcion inscripcion);
        Task SaveChanges();
    }
}
