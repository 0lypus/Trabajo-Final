using System.ComponentModel.DataAnnotations;

namespace Gimnasio.Business.DTOs
{
    public class PostRequestRenovacion
    {
        [Required]
        public DateTime NuevaFechaVencimiento { get; set; }
    }
}
