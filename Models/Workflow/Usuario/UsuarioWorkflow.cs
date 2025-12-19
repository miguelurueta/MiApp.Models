
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Workflow.Usuario
{
  
    [Table("usuario_workflow")]
    public class UsuarioWorkflow
    {
        [Key]
        public int idU_suario { get; set; }

        [Required]
        public int Grupos_Workflow_Rutas_Workflow_id_Ruta { get; set; }

        public int Grupos_Workflow_Id_Grupo { get; set; }

        [Required]
        [StringLength(120)]
        public string login_Usuario { get; set; } = null!;

        [Required]
        [StringLength(45)]
        public string Pasword_Usuario { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string Nombre_Usuario { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string Cargo_Usuario { get; set; } = null!;

        [StringLength(20)]
        public string? Telefono_Usuario { get; set; }

        [StringLength(45)]
        public string? Area_Usuario { get; set; }

        [StringLength(120)]
        public string? Correo_Usuario { get; set; }

        public byte[]? Firma_Usuario { get; set; }

        [Required]
        public DateTime Fecha_Creacion { get; set; }

        [Required]
        public int Cambio_Clave { get; set; }

        [Required]
        public int Intervalo_Usuario { get; set; }

        [Required]
        public string pasw_encript { get; set; } = null!;

        [Required]
        public int numerodias_pasw { get; set; }

        [Required]
        public int Relacion_Gestion { get; set; }

        [Required]
        [StringLength(120)]
        public string Relacion_Gestion_Login { get; set; } = null!;

        [Required]
        public int ESTADO_USUARIO { get; set; }

        [Required]
        public int Permiso_precausar { get; set; }

        [Required]
        public int Permiso_registrar_pago { get; set; }

        [Required]
        public int estado_envio_correo { get; set; }

        [Required]
        public int estado_balanceo_grupo { get; set; }

        [Required]
        public int UTIL_ASIGNA_TAREA { get; set; }

        public DateTime? fecha_limite_acceso { get; set; }
    }

}
