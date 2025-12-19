using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Radicacion.PlantillaRadicado
{
    [Table("ra_rad_estados_modulo_radicacion")]
    public class RaRadEstadosModuloRadicacion
    {
        [Key]
        public long id_estado_radicado { get; set; }

        [Required]
        public int system_plantilla_radicado_id_Plantilla { get; set; }

        [Required]
        public int id_radicado { get; set; }

        [Required]
        [StringLength(120)]
        public required string consecutivo_radicado { get; set; }

        [Required]
        public DateTime fecha_registro { get; set; }

        [Required]
        public int estado { get; set; }

        [Required]
        [StringLength(120)]
        public required string remitente { get; set; }

        [Required]
        public int id_usuario_radicado { get; set; }

        [Required]
        public long id_tarea_workflow { get; set; }

        public int? tipo_doc_entrante_id_Tipo_Doc_Entrante { get; set; }

        [Required]
        public int tipo_plantilla_radicado { get; set; }

        public string log_error_wf_asing { get; set; }
    }
}

