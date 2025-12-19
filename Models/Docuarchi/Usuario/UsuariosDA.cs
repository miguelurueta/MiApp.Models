using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Docuarchi.Usuario
{
    [Table("usuarios_da")]
    public class UsuariosDA
    {
        [Key]
        public int Clave_Usuario { get; set; }
        [Required]
        [StringLength(120)]
        public string idusuario { get; set; }

        [Required]
        public byte[] pasword { get; set; }

        [Required]
        public int consuarchi { get; set; }

        [Required]
        public int almaarchi { get; set; }

        [Required]
        public int importex { get; set; }

        [Required]
        public int actimp { get; set; }

        [Required]
        public int expordata { get; set; }

        [Required]
        public int eliminar { get; set; }

        [Required]
        public int impri { get; set; }

        [Required]
        public int guardar { get; set; }

        [Required]
        public int editarreg { get; set; }

        [Required]
        public int editarimag { get; set; }

        [Required]
        [StringLength(100)]
        public string nombre { get; set; }

        [Required]
        [StringLength(100)]
        public string correo { get; set; }

        [Required]
        [StringLength(100)]
        public string cargo { get; set; }

        [Required]
        public string pasw_encript { get; set; }

        [Required]
        public DateTime fecha_creacion { get; set; }

        [Required]
        public int numerodias_pasw { get; set; }

        [Required]
        public int Relacion_Gestion { get; set; }

        [Required]
        [StringLength(120)]
        public string Relacion_Gestion_Login { get; set; }

        [Required]
        public int EstadoUsuario { get; set; }

        public DateTime? fecha_limite_acceso { get; set; }

        [Required]
        public int Estado_Usuario { get; set; }
    }

}
