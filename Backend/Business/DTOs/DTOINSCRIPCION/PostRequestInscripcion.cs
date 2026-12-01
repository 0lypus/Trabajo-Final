using System.ComponentModel.DataAnnotations;

namespace Gimnasio.Business.DTOs
{
    public class PostRequestInscripcion
    {
        [Range(1, int.MaxValue)]
        public int SocioId { get; set; }

        [Range(1, int.MaxValue)]
        public int ClaseId { get; set; }
    }
}
