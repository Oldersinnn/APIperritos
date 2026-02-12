using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIperritos.Models
{
    [Table("Perro")]
    public class Perrito
    {
        [Key]
        public int IdPerro { get; set; }

        [Required]
        public string? Raza { get; set; }

        [Required]
        public string ? Tamano { get; set; }

        [Required]
        public string ? PaisOrigen { get; set; }

        public int AniosAprox { get; set; }
    }
}
