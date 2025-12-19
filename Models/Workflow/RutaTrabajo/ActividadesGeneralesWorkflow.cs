using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MiApp.Models.Models.Workflow.RutaTrabajo
{
    [Table("actividades_generales_workflow")]
    public class ActividadesGeneralesWorkflow
    {
        [Key]
        public int Id_Actividad_General { get; set; }

        [Required]
        [StringLength(45)]
        public required string Tipo_Actividad { get; set; }

        [Required]
        [StringLength(45)]
        public required string Descripcion_Actividad { get; set; }

        [Required]
        public int Agrupacion_actividad { get; set; }

        [Required]
        [StringLength(120)]
        public required string Nombre_tipo_actividad { get; set; }
    }

}
