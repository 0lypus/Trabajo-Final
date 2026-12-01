namespace Gimnasio.Business.DTOs
{
    public class GetResponseSocio
    {
        public int Id { get; set; }
        public string NumeroSocio { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public DateTime FechaVencimiento { get; set; }
        public bool AlDia { get; set; }
    }
}
