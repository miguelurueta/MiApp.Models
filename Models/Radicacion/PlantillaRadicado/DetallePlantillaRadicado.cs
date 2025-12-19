using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Radicacion.PlantillaRadicado
{
    [Table("detalle_plantilla_radicado")]
    public class DetallePlantillaRadicado
    {
        [Required]
        public int System_Plantilla_Radicado_id_Plantilla { get; set; }

        [Required]
        [StringLength(45)]
        public required string Campo_Plantilla { get; set; }

        [Required]
        [StringLength(100)]
        public required string Tipo_Campo { get; set; }

        [Required]
        [StringLength(45)]
        public required string Comportamiento_Campo { get; set; }

        [StringLength(45)]
        public required string Alias_Campo { get; set; }

        [Required]
        public int Orden_Campo { get; set; }

        public int? Estado_Campo { get; set; }

        [Required]
        [StringLength(100)]
        public required string Descripcion_Campo { get; set; }

        [Required]
        public int Campo_Obligatorio { get; set; }

        [Required]
        public int Campo_rad_interno { get; set; }

        [Required]
        public int Campo_rad_externo { get; set; }

        [Required]
        public int Campo_rad_simple { get; set; }

        [Required]
        public int tam_campo { get; set; }

        [Key]
        public int id_detalle_plantilla_radicado { get; set; }

        [Required]
        [StringLength(30)]
        public required string TagSesion { get; set; }
    }
}

