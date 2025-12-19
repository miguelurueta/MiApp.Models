using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MiApp.Models.Models.Workflow.Eventos
{
    

    [Table("script_actividades")]
    public class ScriptActividades
    {
        [Key]
        public int Id_Script { get; set; }

        [Required]
        public int Listado_Actividades_Workflow_Id_Actividad { get; set; }

        [Required]
        public int Actividades_Generales_Workflow_id_Actividad_General { get; set; }

        [Required]
        [StringLength(45)]
        public required string Nombre_Evento { get; set; }

        [Required]
        public required string Valor_Script { get; set; }

        [Required]
        public int Estado_Script { get; set; }
    }

}
