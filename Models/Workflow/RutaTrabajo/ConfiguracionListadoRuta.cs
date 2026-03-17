using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Workflow.RutaTrabajo
{
    /// <summary>
    /// Representa la configuracion de columnas del listado asociada a una ruta workflow.
    /// </summary>
    [Table("configuracion_listado_ruta")]
    public class ConfiguracionListadoRuta
    {
        /// <summary>
        /// Identificador de configuracion.
        /// </summary>
        [Key]
        [Column("Id_Configuracion")]
        public int Id_Configuracion { get; set; }

        /// <summary>
        /// Identificador de la ruta workflow relacionada.
        /// </summary>
        [Key]
        [Column("Rutas_Workflow_id_Ruta")]
        public int Rutas_Workflow_id_Ruta { get; set; }

        /// <summary>
        /// Id del campo configurado, si aplica.
        /// </summary>
        [Column("id_Campo")]
        public int? id_Campo { get; set; }

        /// <summary>
        /// Nombre logico del campo configurado.
        /// </summary>
        [Required]
        [StringLength(45)]
        [Column("Nombre_Campo")]
        public string Nombre_Campo { get; set; } = string.Empty;

        /// <summary>
        /// Tipo de dato del campo configurado.
        /// </summary>
        [Required]
        [StringLength(45)]
        [Column("Tipo_Campo")]
        public string Tipo_Campo { get; set; } = string.Empty;

        /// <summary>
        /// Indica si el campo participa en la lista de tareas.
        /// </summary>
        [Required]
        [Column("Lista_Tarea")]
        public int Lista_Tarea { get; set; }

        /// <summary>
        /// Orden del campo en la lista de tareas.
        /// </summary>
        [Required]
        [Column("Ordena_Tarea")]
        public int Ordena_Tarea { get; set; }

        /// <summary>
        /// Prioridad del campo en la configuracion.
        /// </summary>
        [Required]
        [Column("Prioridad")]
        public int Prioridad { get; set; }

        /// <summary>
        /// Indica si el valor proviene del campo de radicacion.
        /// </summary>
        [Required]
        [Column("campo_radicado")]
        public int campo_radicado { get; set; }

        /// <summary>
        /// Indica si el valor proviene del tramite.
        /// </summary>
        [Required]
        [Column("campo_tramite")]
        public int campo_tramite { get; set; }

        /// <summary>
        /// Indica si el valor corresponde a fecha de vencimiento.
        /// </summary>
        [Required]
        [Column("campo_fecha_vence")]
        public int campo_fecha_vence { get; set; }

        /// <summary>
        /// Indica si el valor corresponde al beneficiario.
        /// </summary>
        [Required]
        [Column("Campo_beneficiario")]
        public int Campo_beneficiario { get; set; }

        /// <summary>
        /// Indica si participa en la lista de gestion del tramite.
        /// </summary>
        [Required]
        [Column("Lista_gestion_tamite")]
        public int Lista_gestion_tamite { get; set; }

        /// <summary>
        /// Orden del campo dentro de la lista de gestion del tramite.
        /// </summary>
        [Required]
        [Column("Orden_lista_gestion_tamite")]
        public int Orden_lista_gestion_tamite { get; set; }

        /// <summary>
        /// Indica si el campo representa el codigo de barras.
        /// </summary>
        [Required]
        [Column("campo_codigo_barras")]
        public int campo_codigo_barras { get; set; }
    }
}
