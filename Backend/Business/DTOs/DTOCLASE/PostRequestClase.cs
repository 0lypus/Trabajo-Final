using System.ComponentModel.DataAnnotations;

namespace Gimnasio.Business.DTOs
{
    public class PostRequestClase
    {
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(300)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        public DateTime FechaHora { get; set; }

        [Range(1, 600)]
        public int DuracionMinutos { get; set; }

        [Range(1, 500)]
        public int CupoMaximo { get; set; }

        [Range(1, int.MaxValue)]
        public int ProfesorId { get; set; }
    }
}
