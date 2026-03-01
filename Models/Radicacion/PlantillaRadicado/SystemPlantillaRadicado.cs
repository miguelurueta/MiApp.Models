using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Radicacion.PlantillaRadicado
{
    [Table("system_plantilla_radicado")]
    public class SystemPlantillaRadicado
    {
        [Key]
        public int id_Plantilla { get; set; }

        [Required]
        [StringLength(45)]
        public required string Nombre_Plantilla_Radicado { get; set; }

        [Required]
        [StringLength(45)]
        public required string Tipo_Plantilla { get; set; }

        [Required]
        public DateTime Fecha_Creacion { get; set; }

        [Required]
        public int Estado_Plantilla { get; set; }

        [Required]
        public long Consecutivo_Rad { get; set; }

        [Required]
        public long Consecutivo_CodBarra { get; set; }

        public int Valida_dest_Ext { get; set; }

        public int Util_Radic_General { get; set; }

        public int EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA { get; set; }

        public int util_fecha_vencimiento { get; set; }

        public int util_cita_respuesta { get; set; }

        public int util_default_respuesta { get; set; }

        public int util_codigo_corto_radicado { get; set; }

        public int Util_activo_plantilla_pqr { get; set; }

        public int Util_activo_plantilla_codigo_simple { get; set; }

        [Required]
        public int util_activo_plantilla_flujo { get; set; }

        [Required]
        public int Util_activo_plantilla_default_rad_interno { get; set; }

        [Required]
        public int util_evalua_periodo_general { get; set; }

        [Required]
        public int utill_evalua_periodo_pqr { get; set; }

        [Required]
        public int util_evalua_periodo_interno { get; set; }

        [Required]
        public int util_evalua_festivo { get; set; }

        [Required]
        public int util_tipo_modulo_envio { get; set; }

        [Required]
        public int util_consecutivo_general { get; set; }

        [Required]
        public int util_default_simple { get; set; }

        [Required]
        public int util_estado_pendiente_rad { get; set; }

        [Required]
        public int utilIncuyeConsecutivoArea { get; set; }

        [Required]
        public int utilConseTipoRad { get; set; }
        [Required]
        public int util_default_radicado { get; set; }  
    }
}
