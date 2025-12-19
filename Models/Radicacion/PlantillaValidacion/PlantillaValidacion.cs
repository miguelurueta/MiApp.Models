using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Radicacion.PlantillaValidacion
{
    [Table("plantilla_validacion")]
    public class Plantillavalidacion
    {
        [Key]
        [Column("Id_Plantilla_Validacion")]
        public int Id_Plantilla_Validacion { get; set; }

        [Required]
        [StringLength(45)]
        [Column("Nombre_Plantilla")]
        public string Nombre_Plantilla { get; set; }

        [Required]
        [Column("Estado_Plantilla")]
        public int Estado_Plantilla { get; set; }

        [Required]
        [Column("Habilita_Ubicacion")]
        public int Habilita_Ubicacion { get; set; }

        [Required]
        [Column("PLANTILLA_DEFAULT_GUIA")]
        public int PLANTILLA_DEFAULT_GUIA { get; set; }
    }
}
