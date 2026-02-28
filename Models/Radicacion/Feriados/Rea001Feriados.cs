using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Radicacion.Feriados
{
    /// <summary>
    /// Modelo Dapper para la tabla rea_001_feriados.
    /// Fuente: docuarchi.rea_001_feriados.
    /// </summary>
    [Serializable]
    [Table("rea_001_feriados")]
    public class Rea001Feriados
    {
        /// <summary>
        /// Identificador primario del registro de feriado (ID_FERIADO).
        /// </summary>
        [Key]
        [Column("ID_FERIADO")]
        public int IdFeriado { get; set; }

        /// <summary>
        /// Nombre del dia feriado (DIA_FERIADO).
        /// </summary>
        [Required]
        [StringLength(120)]
        [Column("DIA_FERIADO")]
        public string DiaFeriado { get; set; } = string.Empty;

        /// <summary>
        /// Descripcion del feriado (DESCRIPCION_FERIADO).
        /// </summary>
        [Required]
        [StringLength(250)]
        [Column("DESCRIPCION_FERIADO")]
        public string DescripcionFeriado { get; set; } = string.Empty;

        /// <summary>
        /// Fecha calendario del feriado (FECHA_FERIADO).
        /// </summary>
        [Required]
        [Column("FECHA_FERIADO")]
        public DateTime FechaFeriado { get; set; }

        /// <summary>
        /// Ano del feriado (AÑO_FERIADO).
        /// </summary>
        [Required]
        [Column("AÑO_FERIADO")]
        public int AnioFeriado { get; set; }

        /// <summary>
        /// Pais asociado al feriado (PAIS_FERIADO).
        /// </summary>
        [Required]
        [StringLength(250)]
        [Column("PAIS_FERIADO")]
        public string PaisFeriado { get; set; } = string.Empty;

        /// <summary>
        /// Estado del dia (ESTADO_DIA). Default en BD: 1.
        /// </summary>
        [Required]
        [Column("ESTADO_DIA")]
        public int EstadoDia { get; set; }
    }
}
