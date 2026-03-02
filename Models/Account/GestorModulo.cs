namespace MiApp.Models.Account
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("gestor_modulos")]
    public class GestorModulo
    {
        [Key]
        public int ID_MODULO { get; set; }

        [Required]
        public int EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA { get; set; }

        [Required]
        [StringLength(120)]
        public required string NOMBRE_MODULO { get; set; }

        [Required]
        [StringLength(120)]
        public required string IP_SERVER_MODULO { get; set; }

        [Required]
        [StringLength(120)]
        public required string DB_NAME_MODULO { get; set; }

        [Required]
        [StringLength(20)]
        public required string USER_DBMS_MODULO { get; set; }

        [Required]
        [StringLength(120)]
        public required string PASW_DBMS_MODULO { get; set; }

        [Required]
        [StringLength(80)]
        public required string TYPE_DBMS_MODULO { get; set; }

        [Required]
        public required int ESTADO_MODULO { get; set; }

        [Required]
        public required string DESCRIPCION_MODULO { get; set; }

        [Required]
        public int NUMERO_DBMS_CONEX { get; set; }

        [Required]
        public int ACTIVA_POOL_DBMS { get; set; }

        [Required]
        [StringLength(10)]
        public required string VERSION_MODULO { get; set; }

        [Required]
        public int ENCRIPT_PASW { get; set; }

        [Required]
        public int ACTIVA_WEB_SERVICE { get; set; }

        [StringLength(200)]
        public required string URL_WEB_SERVICE { get; set; }

        [StringLength(120)]
        public required string USER_WEB_SERVICE { get; set; }

        [StringLength(250)]
        public required string PASW_WEB_SERVICE { get; set; }

        [Required]
        [StringLength(80)]
        public required string TIPO_MODULO { get; set; }

        [Required]
        public int DEFAULT_MODULO { get; set; }

        [Required]
        public int WF_DEFAULT_GESTOR { get; set; }

        [Required]
        [StringLength(10)]
        public required string defaultDbAlias { get; set; }
        [Required]
        public int RequiereSegundoFactor { get; set; }
        [Required]
        public int SecondFactorProviderType { get; set; }
        [Required]
        public int SegundoFactorTiempoExpira { get; set; }
    }

}
