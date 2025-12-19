using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Radicacion.PlantillaRadicado
{
    [Table("ra_valores_campos_seleccion_plantilla_radicado")]
    public class RaValoresCamposSeleccionPlantillaRadicado
    {
        [Key]
        [Column("Id_valor_campo")]
        public int Id_valor_campo { get; set; }

        [Required]
        [Column("System_Plantilla_Radicado_id_Plantilla")]
        public uint System_Plantilla_Radicado_id_Plantilla { get; set; }

        [Required]
        [StringLength(45)]
        [Column("Campo_Plantilla")]
        public required string Campo_Plantilla { get; set; }

        [Required]
        [StringLength(240)]
        [Column("Valor_Campo_Plantilla")]
        public required string Valor_Campo_Plantilla { get; set; }
    }
}

