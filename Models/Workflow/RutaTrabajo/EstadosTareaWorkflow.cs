using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Workflow.RutaTrabajo
{
    /// <summary>
    /// Modelo de persistencia para ESTADOS_TAREA_WORKFLOW.
    /// </summary>
    [Table("ESTADOS_TAREA_WORKFLOW")]
    public sealed class EstadosTareaWorkflow
    {
        [Key]
        public long Id { get; set; }

        [Column("Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta")]
        public int Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta { get; set; }

        [Column("Inicio_Tareas_Workflow_id_Tarea")]
        public long Inicio_Tareas_Workflow_id_Tarea { get; set; }

        [Column("Id_Actividad")]
        public int Id_Actividad { get; set; }

        [Column("FECHA_INICIO")]
        public DateTime FECHA_INICIO { get; set; }

        [Column("FECHA_SELECCION")]
        public DateTime? FECHA_SELECCION { get; set; }

        [Column("Duracion_Inicio_Seleccion")]
        public long Duracion_Inicio_Seleccion { get; set; }

        [Column("ESTADO_PRIORIDAD")]
        public int ESTADO_PRIORIDAD { get; set; }

        [Column("ESTADO_TAREA")]
        public int ESTADO_TAREA { get; set; }

        [Column("Id_Usuario")]
        public int Id_Usuario { get; set; }

        [Column("ID_FLUJO_TRABAJO")]
        public int ID_FLUJO_TRABAJO { get; set; }

        [Column("ID_ACTIVIDAD_FLUJO_TRABAJO")]
        public int ID_ACTIVIDAD_FLUJO_TRABAJO { get; set; }

        [Column("ID_USUARIO_WORKFLOW_FLUJO_TRABAJO")]
        public int ID_USUARIO_WORKFLOW_FLUJO_TRABAJO { get; set; }

        [Column("ESTADO_RECUPERACION_FLUJO_TRABAJO")]
        public int ESTADO_RECUPERACION_FLUJO_TRABAJO { get; set; }

        [Column("ESTADO_ACTIVIDA_MODULO_RAD")]
        public int ESTADO_ACTIVIDA_MODULO_RAD { get; set; }
    }
}
