using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MiApp.Models.Models.Workflow.Usuario
{
    [Table("intervalo_alarmas_usuario")]
    public class IntervaloAlarmasUsuario
    {
        [Key]
        public int Usuario_Workflow_idu_suario { get; set; }

        [Required]
        [StringLength(45)]
        public required string login_Usuario { get; set; }

        [Required]
        public int Intervalo { get; set; }
    }

}
