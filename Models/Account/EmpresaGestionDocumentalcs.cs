namespace MiApp.Models.Account
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("empresa_gestion_documental")]
    public class EmpresaGestionDocumental
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID_EMPRESA { get; set; }

        [Required(ErrorMessage = "El NIT de la empresa es obligatorio")]
        [StringLength(20)]
        public required string NIT_EMPRESA { get; set; }

        [Required(ErrorMessage = "La razón social es obligatoria")]
        [StringLength(45)]
        public string? RAZON_SOCIAL_EMPRESA { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria")]
        [StringLength(120)]
        public required string DIRECCIONEMPRESA { get; set; }

        [Required(ErrorMessage = "El representante legal es obligatorio")]
        [StringLength(120)]
        public required string REPLEGAL_EMPRESA { get; set; }

        public int? CODIGO_ORGANICO_ACTIVO { get; set; }

        public DateTime? FECHA_CREACION { get; set; }

        [StringLength(255)]
        public required string TELEFONOS_EMPRESA { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio")]
        public int ESTADO_EMPRESA { get; set; }

        [Required]
        [StringLength(10)]
        public string CODIGO_CAMARA { get; set; } = "40";

        [Required]
        [StringLength(10)]
        public string VALIDA_VISOR_EXPRES { get; set; } = "0";
    }

}
