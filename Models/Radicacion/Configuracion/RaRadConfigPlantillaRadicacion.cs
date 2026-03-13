using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Radicacion.Configuracion
{
    /// <summary>
    /// Modelo de configuración de plantilla de radicación basado en la estructura real de la tabla.
    /// </summary>
    [Table("ra_rad_config_plantilla_radicacion")]
    public class RaRadConfigPlantillaRadicacion
    {
        [Key]
        public int id_rad_config_plantilla_radicacion { get; set; }

        public int system_plantilla_radicado_id_Plantilla { get; set; }

        public int Tipo_radicacion_plantilla { get; set; }

        public string? Descripcion_tipo_radicacion { get; set; }

        public int util_notificacion_remitente { get; set; }

        public int util_notificacion_destinatario { get; set; }

        public int util_valida_restriccion_radicacion { get; set; }
    }
}
