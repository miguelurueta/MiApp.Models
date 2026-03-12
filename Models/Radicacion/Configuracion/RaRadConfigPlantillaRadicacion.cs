using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Radicacion.Configuracion
{
    /// <summary>
    /// Modelo de configuración de plantilla de radicación.
    /// </summary>
    [Table("ra_rad_config_plantilla_radicacion")]
    public class RaRadConfigPlantillaRadicacion
    {
        [Key]
        public int id_config_plantilla_radicacion { get; set; }

        public int system_plantilla_radicado_id_Plantilla { get; set; }

        public int Tipo_radicacion_plantilla { get; set; }

        public int? requiere_respuesta { get; set; }

        public int? util_tipo_modulo_envio { get; set; }

        public int? estado { get; set; }
    }
}
