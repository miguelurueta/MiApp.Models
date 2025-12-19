using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Docuarchi.Grupo
{
    [Table("grupos_da")]
    public class GruposDa
    {
        [Key]
        public int Clave_Grupo { get; set; }

        [Required]
        [StringLength(20)]
        public string idgrupo { get; set; } = string.Empty;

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
        public string area { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string correo { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string descripcion { get; set; } = string.Empty;
    }

}
