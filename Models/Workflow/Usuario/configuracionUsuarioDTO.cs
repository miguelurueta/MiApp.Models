using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Workflow.Usuario
{
    /// <summary>
    /// Modelo minimo tipado para consultar la configuracion de listado asociada a un usuario workflow.
    /// </summary>
    [Table("configuracion_usuario")]
    public class configuracionUsuarioDTO
    {
        /// <summary>
        /// Identificador tecnico del registro de configuracion.
        /// </summary>
        [Key]
        public int id_config { get; set; }

        /// <summary>
        /// Usuario workflow asociado a la configuracion.
        /// </summary>
        [Required]
        public int Usuario_Workflow_idU_suario { get; set; }

        /// <summary>
        /// Numero de tareas a visualizar en la lista.
        /// </summary>
        public int? Numero_Tarea_Lista { get; set; }

        /// <summary>
        /// Fecha inicial de filtro/listado configurada para el usuario.
        /// </summary>
        public DateTime? Fecha_ini_Lista { get; set; }

        /// <summary>
        /// Fecha final de filtro/listado configurada para el usuario.
        /// </summary>
        public DateTime? Fecha_Fin_Lista { get; set; }
    }
}
