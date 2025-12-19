using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Radicacion.PlantillaValidacion
{
    [Table("campos_plantilla_validacion")]
    public class CamposPlantillaValidacion
    {
        [Key]
        [Column("Id_campo_Plantilla")]
        public int Id_campo_Plantilla { get; set; }

        [Required]
        [Column("Plantilla_Validacion_Id_Plantilla_Validacion")]
        public int Plantilla_Validacion_Id_Plantilla_Validacion { get; set; }

        [Required]
        [StringLength(120)]
        [Column("Nombre_Campo")]
        public string Nombre_Campo { get; set; }

        [StringLength(120)]
        [Column("Tipo_Campo")]
        public string Tipo_Campo { get; set; }

        [Required]
        [Column("Unico_campo")]
        public int Unico_campo { get; set; }

        [Required]
        [Column("Aloja_null_campo")]
        public int Aloja_null_campo { get; set; }

        [Required]
        [Column("Visible_Campo")]
        public int Visible_Campo { get; set; }

        [Required]
        [Column("Obligatorio_Campo")]
        public int Obligatorio_Campo { get; set; }

        [Required]
        [Column("Orden_Campos")]
        public int Orden_Campos { get; set; }

        [Required]
        [Column("Campo_Primari_key")]
        public int Campo_Primari_key { get; set; }

        [StringLength(120)]
        [Column("CAMPO_RELACION_GUIA")]
        public string CAMPO_RELACION_GUIA { get; set; }

        [Required]
        [Column("Unico_campo_pqr")]
        public int Unico_campo_pqr { get; set; }

        [Required]
        [Column("Aloja_null_campo_pqr")]
        public int Aloja_null_campo_pqr { get; set; }

        [Required]
        [Column("Visible_Campo_pqr")]
        public int Visible_Campo_pqr { get; set; }

        [Required]
        [Column("Obligatorio_Campo_pqr")]
        public int Obligatorio_Campo_pqr { get; set; }

        [Required]
        [Column("Campo_Iidenti_pqr")]
        public int Campo_Iidenti_pqr { get; set; }

        [Required]
        [Column("Campo_anualidad_pqr")]
        public int Campo_anualidad_pqr { get; set; }

        [Required]
        [Column("Campo_nombre_pqr")]
        public int Campo_nombre_pqr { get; set; }

        [StringLength(120)]
        [Column("Aleas_Campo_pqr")]
        public string Aleas_Campo_pqr { get; set; }

        [Required]
        [Column("Campo_correo_electrnico_pqr")]
        public int Campo_correo_electrnico_pqr { get; set; }

        [StringLength(120)]
        [Column("CAMPO_RELACION_RAD_INTERNA")]
        public string CAMPO_RELACION_RAD_INTERNA { get; set; }

        [Required]
        [Column("valida_capital_text")]
        public int valida_capital_text { get; set; }

        [Required]
        [Column("Campo_clasifcacion_identificacion_pqr")]
        public int Campo_clasifcacion_identificacion_pqr { get; set; }

        [Required]
        [Column("Campo_clasificacion_identificacion")]
        public int Campo_clasificacion_identificacion { get; set; }

        [Required]
        [Column("Campo_clasificacion_poblacion_pqr")]
        public int Campo_clasificacion_poblacion_pqr { get; set; }

        [Required]
        [Column("Campo_clasificacion_poblacion")]
        public int Campo_clasificacion_poblacion { get; set; }

        [Required]
        [Column("Campo_clasificacion_sexo_pqr")]
        public int Campo_clasificacion_sexo_pqr { get; set; }

        [Required]
        [Column("Campo_clasificacion_sexo")]
        public int Campo_clasificacion_sexo { get; set; }

        [Required]
        [Column("tipo_iteractua_campo")]
        public int tipo_iteractua_campo { get; set; }

        [Required]
        [Column("tipo_agrupacion_campo")]
        public int tipo_agrupacion_campo { get; set; }
    }
}

