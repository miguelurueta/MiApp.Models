using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Workflow.RutaTrabajo
{
    [Table("rutas_workflow")]
    public class RutasWorkflow
    {
        [Key]
        public int id_Ruta { get; set; }

        [Required]
        [StringLength(45)]
        public required string Nombre_Ruta { get; set; }

        [Required]
        [StringLength(45)]
        public required string Descripcion_Ruta { get; set; }

        [Required]
        public DateTime Fecha_Creacion { get; set; }

        [Required]
        public int Estado_Ruta { get; set; }

        [Required]
        public byte[] Archivo_Plantilla { get; set; }

        [Required]
        [StringLength(255)]
        public string Ruta_Archivo_Server { get; set; }

        public string Archivo_Plantilla_Mindifucion { get; set; }
    }

}
