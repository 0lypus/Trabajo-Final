using System.ComponentModel.DataAnnotations;

namespace Gimnasio.Business.DTOs
{
    public class PostRequestSocio
    {
        [Required]
        [StringLength(80)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(80)]
        public string Apellido { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(120)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Telefono { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string NumeroSocio { get; set; } = string.Empty;

        [Required]
        public DateTime FechaVencimiento { get; set; }
    }
}
