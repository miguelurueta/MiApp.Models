using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Radicacion.PlantillaValidacion
{
    [Table("rel_campos_val_radic")]
    public class RelCamposValRadic
    {
        [Key]
        public int id_rel_val_radic { get; set; }

        [Required]
        public int Plantilla_Validacion_Id_Plantilla_Validacion { get; set; }

        [Required]
        public int Script_actividades_Id_Script { get; set; }

        [Required]
        [StringLength(120)]
        public string Campo_Fuente_Plan_Valid { get; set; }

        [Required]
        [StringLength(120)]
        public string Tipo_Campo_Fuente_Plan_valid { get; set; }

        [Required]
        [StringLength(120)]
        public string Campo_Destino_Plan_Radic { get; set; }

        [Required]
        [StringLength(12)]
        public string Tipo_Campo_Destino_Plan_Radic { get; set; }
    }
}
