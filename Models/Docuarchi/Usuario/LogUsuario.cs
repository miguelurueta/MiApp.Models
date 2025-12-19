using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MiApp.Models.Models.Docuarchi.Usuario
{
    [Table("log_usuario")]
    public class LogUsuario
    {
        [Key]
        public int id_log { get; set; }

        [Required]
        public int Usuario_Workflow_idU_suario { get; set; }

        [Required]
        public DateTime Fecha_Inicio_Seccion { get; set; }

        public DateTime? Fecha_Fin_Seccion { get; set; }

        [StringLength(100)]
        public string? Direccion_ip_Nombre { get; set; }

        public string? Valor_Log { get; set; }
    }

}
