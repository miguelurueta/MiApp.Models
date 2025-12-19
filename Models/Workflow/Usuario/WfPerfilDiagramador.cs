using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MiApp.Models.Models.Workflow.Usuario
{
    [Table("wf_perfil_diagramador")]
    public class WfPerfilDiagramador
    {
        [Key]
        public int ID_PERFIL_DIAGRAMADOR { get; set; }

        [Required]
        public int usuario_workflow_idU_suario { get; set; }

        [Required]
        public int IMPORTADOR_RUTA { get; set; }

        [Required]
        public int CREA_FLUJO_TRABAJO { get; set; }

        [Required]
        public int AGREGA_ACTIVIDAD { get; set; }

        [Required]
        public int CONECTA_ACTIVIDAD { get; set; }

        [Required]
        public int ELIMINA_ACTIVIDAD { get; set; }

        [Required]
        public int ELIMINA_CONECTOR { get; set; }

        [Required]
        public int DIAGRAMADOR { get; set; }

        [Required]
        public int MIGRACION { get; set; }
    }

}
