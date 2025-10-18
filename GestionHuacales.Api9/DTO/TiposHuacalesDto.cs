using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionHuacales.Api9.Models;

public class TiposHuacalesDto
{
        [Key]
        public int TipoId { get; set; } 
        public string Descripcion { get; set; } = string.Empty;
        public int Existencia { get; set; }
}
