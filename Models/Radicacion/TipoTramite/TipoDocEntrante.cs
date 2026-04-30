using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Radicacion.TipoTramite
{
    [Table("tipo_doc_entrante")]
    public class TipoDocEntrante
    {
        [Key]
        public int id_Tipo_Doc_Entrante { get; set; }

        [Required]
        [StringLength(100)]
        public required string Descripcion_Doc { get; set; }

        [Required]
        public int system_plantilla_radicado_id_plantilla { get; set; }

        public int? numero_dias_vence { get; set; }

        [Required]
        public int estado_tipo_documento { get; set; }

        [Required]
        public int flow_tipo { get; set; }

        [Required]
        public int requiere_respuesta { get; set; }

        [Required]
        public int codigo_gabinete_workflow { get; set; }

        [StringLength(45)]
        public string nombre_gabinete_workflow { get; set; }

        public int? tipo_activo_pqr { get; set; }

        public int? obliga_respuesta_radicado_tramite { get; set; }

        [Required]
        public int resp_correo_fisico_electronico { get; set; }

        [Required]
        public int id_ruta { get; set; }

        public int? ID_RA_WF_GRUPOS_WORKFLOW_TRAMITE { get; set; }

        public int? ID_WF_FLUJOS_TRABAJO { get; set; }

        public int? tipo_activo_rad_interno { get; set; }

        [StringLength(255)]
        public string nombre_tramite { get; set; }

        [StringLength(45)]
        public string tipo_registro { get; set; }

        [StringLength(255)]
        public string descripcion_tramite { get; set; }

        [Required]
        public int tipo_tramite { get; set; }

        [Required]
        public int estado_ruta_open_close { get; set; }

        [Required]
        public int obliga_exp_radicado { get; set; }

        [Required]
        public int activo_modulo_respuesta { get; set; }

        [Required]
        public int util_tipo_modulo_envio { get; set; }

        [Required]
        public int util_producion_documental { get; set; }

        [Required]
        public int util_envio_correo_certificado { get; set; }

        [Required]
        public int util_firma_digital_protocolo_respuesta { get; set; }

        [Required]
        public int util_agrega_digital_protocolo_respuesta { get; set; }

        [Required]
        public int tipo_tramite_entrante_saliente { get; set; }

        public int? ra_auto_registro_expediente_id_auto_registro { get; set; }

        [Required]
        public int wf_copia_doc_expediente_actualiza_exped_gabinete { get; set; }

        [Required]
        public int wf_auto_vincula_doc_expediente_actualiza_exped_gabinete { get; set; }

        [Required]
        public int wf_copia_doc_expediente_produc_actualiza_exped_gabinete { get; set; }

        [Required]
        public int util_auto_vincula_migracion { get; set; }

        [Required]
        public int id_gabinete { get; set; }

        [Required]
        public int util_radicacion_simple { get; set; }

        [Required]
        public int util_nivel_padre_auto_vincula { get; set; }

        [Required]
        public int util_opcion_auto_vincula { get; set; }

        [Required]
        public int util_Estado_Crea_ExpedienteSII { get; set; }

        [Required]
        public int util_Estado_Multiple_expedienteSII { get; set; }

        public int? Id_ser_servicioIntegracion { get; set; }
    }
}
