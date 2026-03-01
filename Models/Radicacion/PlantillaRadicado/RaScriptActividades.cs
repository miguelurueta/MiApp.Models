using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Radicacion.PlantillaRadicado
{
    [Table("ra_script_actividades")]
    public class RaScriptActividades
    {
        [Key]
        public int Id_Script { get; set; }

        [Required]
        public int system_plantilla_radicado_id_Plantilla { get; set; }

        [Required]
        [StringLength(120)]
        public required string NOMBRE_PLANTILLA { get; set; }

        [Required]
        [StringLength(120)]
        public required string NOMBRE_CAMPO { get; set; }

        [Required]
        [StringLength(120)] 
        public required string TIPO_SCRIPT { get; set; }

        [Required]
        [StringLength(120)]
        public required string COMBINACION_TECLA { get; set; }

        public required string Valor_Script { get; set; }

        [Required]
        public int Estado_Script { get; set; }

        [Required]
        [StringLength(120)]
        public required string PLATAFORMA_SCRIPT { get; set; }
    }
}
