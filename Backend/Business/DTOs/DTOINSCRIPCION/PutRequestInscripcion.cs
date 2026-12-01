using System.ComponentModel.DataAnnotations;

namespace Gimnasio.Business.DTOs
{
    public class PutRequestInscripcion
    {
        [Range(0, 1)]
        public int Estado { get; set; }
    }
}
