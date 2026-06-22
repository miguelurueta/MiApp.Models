using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.GestionCorrespondencia
{
    [Obsolete("Use MiApp.Models.Models.GestionCorrespondencia.Core.RaRespuestaRadicado.")]
    public class RaRespuestaRadicado : Core.RaRespuestaRadicado
    {
    }

    [Obsolete("Use MiApp.Models.Models.GestionCorrespondencia.Core.RaAnexoRespuesta.")]
    [Table("ra_anexos_respuesta")]
    public sealed class RaAnexoRespuesta
    {
        [Key]
        [Column("id_anexo_respuesta")]
        public int IdAnexoRespuesta { get; set; }

        [Required]
        [Column("ra_respuesta_radicado_ID_RESPUESTA_RADICADO")]
        public long IdRespuestaRadicado { get; set; }

        [Required]
        [Column("id_imagen_gabinete")]
        public long IdImagenGabinete { get; set; }

        [Required]
        [MaxLength(10)]
        [Column("nombre_gabinete")]
        public string NombreGabinete { get; set; } = string.Empty;

        [Required]
        [MaxLength(120)]
        [Column("nombre_archivo")]
        public string NombreArchivo { get; set; } = string.Empty;
    }
}
