using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.GestorDocumental.ConfiguracionUpload
{
    [Table("ra_config_upload_gestion")]
    public class RaConfiguracionUploadModel
    {
        [Key]
        [Column("ID_CONFIG_UPLOAD_GESTION")]
        public int? IdConfigUploadGestion { get; set; }

        [Column("EXTENSION_UPLOAD")]
        public string? ExtensionUpload { get; set; }

        [Column("LENG_UPLOAD")]
        public long? LengUpload { get; set; }

        [Column("NAME_PROCESO")]
        public string? NameProceso { get; set; }

        [Column("ESTADO_PROCESO")]
        public int? EstadoProceso { get; set; }
    }
}
