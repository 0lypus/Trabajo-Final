namespace Gimnasio.Business.DTOs
{
    public class GetResponseClase
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaHora { get; set; }
        public int DuracionMinutos { get; set; }
        public int CupoMaximo { get; set; }
        public int ProfesorId { get; set; }
        public string ProfesorNombre { get; set; } = string.Empty;
        public int Inscritos { get; set; }
        public int CuposDisponibles { get; set; }
    }
}
