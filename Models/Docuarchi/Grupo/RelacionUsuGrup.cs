using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Docuarchi.Grupo
{
    [Table("relacion_usu_grup")]
    public class RelacionUsuGrup
    {
        [Key]
        public int USUARIOS_DA_Clave_Usuario { get; set; }

        [Required]
        public int GRUPOS_DA_Clave_Grupo { get; set; }
    }

}
