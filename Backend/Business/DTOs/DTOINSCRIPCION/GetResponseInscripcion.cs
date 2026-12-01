namespace Gimnasio.Business.DTOs
{
    public class GetResponseInscripcion
    {
        public int Id { get; set; }
        public int SocioId { get; set; }
        public string SocioNombre { get; set; } = string.Empty;
        public int ClaseId { get; set; }
        public string ClaseNombre { get; set; } = string.Empty;
        public DateTime FechaInscripcion { get; set; }
        public int EstadoId { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}
