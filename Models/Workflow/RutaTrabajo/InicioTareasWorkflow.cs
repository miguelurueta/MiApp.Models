using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Workflow.RutaTrabajo
{
    /// <summary>
    /// Modelo de persistencia para INICIO_TAREAS_WORKFLOW.
    /// </summary>
    [Table("INICIO_TAREAS_WORKFLOW")]
    public sealed class InicioTareasWorkflow
    {
        [Key]
        [Column("ID_TAREA")]
        public long ID_TAREA { get; set; }

        [Column("Rutas_Workflow_id_Ruta")]
        public int Rutas_Workflow_id_Ruta { get; set; }

        [Column("Fecha_Ini_Workflow")]
        public DateTime Fecha_Ini_Workflow { get; set; }

        [Column("Flag_sistema")]
        public int Flag_sistema { get; set; }

        [Column("id_dat_ext")]
        public int id_dat_ext { get; set; }
    }
}
