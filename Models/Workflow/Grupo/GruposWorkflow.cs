using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiApp.Models.Models.Workflow.Grupo
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("grupos_workflow")]
    public class GruposWorkflow
    {
        [Key]
        public int Id_Grupo { get; set; }

        [Required]
        public int Rutas_Workflow_id_Ruta { get; set; }

        [Required]
        [StringLength(45)]
        public required string Nombre_Grupo { get; set; }

        [Required]
        public DateTime Fecha_Creacion { get; set; }

        [Required]
        public int Estado_Grupo { get; set; }

        public int id_Actividad { get; set; }
    }

}
