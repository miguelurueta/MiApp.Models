using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Radicacion.Tramite
{
    /// <summary>
    /// Modelo de estado de radicado para listado de pendientes.
    /// </summary>
    [Table("ra_rad_estados_modulo_radicacion")]
    public class raradestadosmoduloradicacion
    {
        /// <summary>Identificador interno del estado de radicado.</summary>
        [Key]
        [Column("id_estado_radicado")]
        public long id_estado_radicado { get; set; }

        /// <summary>Plantilla de radicado asociada.</summary>
        [Required]
        [Column("system_plantilla_radicado_id_Plantilla")]
        public int system_plantilla_radicado_id_Plantilla { get; set; }

        /// <summary>Consecutivo visible del radicado.</summary>
        [Required]
        [StringLength(120)]
        [Column("consecutivo_radicado")]
        public string consecutivo_radicado { get; set; } = string.Empty;

        /// <summary>Nombre remitente del radicado.</summary>
        [Required]
        [StringLength(120)]
        [Column("remitente")]
        public string remitente { get; set; } = string.Empty;

        /// <summary>Fecha de registro del radicado.</summary>
        [Required]
        [Column("fecha_registro")]
        public DateTime fecha_registro { get; set; }

        /// <summary>Usuario radicador asociado al registro.</summary>
        [Required]
        [Column("id_usuario_radicado")]
        public int id_usuario_radicado { get; set; }

        /// <summary>Estado lógico del registro.</summary>
        [Required]
        [Column("estado")]
        public int estado { get; set; }
    }
}
