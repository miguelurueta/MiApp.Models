using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Radicacion.PlantillaRadicado
{
    [Table("ra_rad_tipo_radicacion")]
    public class RaRadTipoRadicacion
    {
        [Key]
        [Column("IdRadTipoRadicacion")]
        public uint IdRadTipoRadicacion { get; set; }

        [Required]
        [Column("IdTipoRadicado")]
        public uint IdTipoRadicado { get; set; }

        [Required]
        [StringLength(30)]
        [Column("TipoRadicado")]
        public required string TipoRadicado { get; set; }
    }
}
