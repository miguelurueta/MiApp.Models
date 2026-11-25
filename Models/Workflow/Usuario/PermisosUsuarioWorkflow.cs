using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Workflow.Usuario
{
    [Table("permisos_usuario_workflow")]
    public class PermisosUsuarioWorkflow
    {
        [Key]
        public int idPermisos_Usuario_Workflow { get; set; }

        [Required]
        public int Usuario_Workflow_idU_suario { get; set; }

        [Required]
        public int Seleccion_Manual { get; set; }

        [Required]
        public int Seleccion_Automatico { get; set; }

        [Required]
        public int Actualizar_Imagen { get; set; }

        [Required]
        public int Datos_Externos { get; set; }

        [Required]
        public int Interactuar_Aplicaciones { get; set; }

        [Required]
        public int Interactuar_Mensajeria { get; set; }

        [Required]
        public int Interactuar_Alertas { get; set; }

        [Required]
        public int Editar_Indice_Imagen { get; set; }

        [Required]
        public int Cambio_Ruta { get; set; }

        [Required]
        public int Interactuar_Anotaciones { get; set; }

        [Required]
        public int Interactuar_Pendiente { get; set; }

        [Required]
        public int Agregar_Firma { get; set; }

        [Required]
        public int Agregar_Stamp { get; set; }

        [Required]
        public int Adjuntar_Imagenes_usuario { get; set; }

        [Required]
        public int Imprimir_Imagenes { get; set; }

        [Required]
        public int Ejecutar_Codigo_Default { get; set; }

        [Required]
        public int Adjuntar_Imagenes_predeterminada { get; set; }

        [Required]
        public int Adjuntar_Sello { get; set; }

        [Required]
        public int Cambio_Usuario { get; set; }

        [Required]
        public int Recuperar_Tarea { get; set; }

        [Required]
        public int Unir_Tarea { get; set; }

        [Required]
        public int Duplicar_documento { get; set; }

        [Required]
        public int Agregar_documento_libre { get; set; }

        [Required]
        public int Agregar_documento_trd { get; set; }

        [Required]
        public int Editar_Indice_Workflow { get; set; }

        [Required]
        public int SELECIONA_ACTIVIDAD_AREA_WORKFLOW { get; set; }

        [Required]
        public int SELECIONA_ACTIVIDAD_USUARIO_WORKFLOW { get; set; }

        [Required]
        public int REASIGNA_TAREA { get; set; }

        [Required]
        public int RESPUESTA_LIBRE { get; set; }

        [Required]
        public int COMPARTE_USUARIO_INTERNO { get; set; }

        [Required]
        public int COMPARTE_CORREO_ELECTRONICO { get; set; }

        [Required]
        public int ESTADO_PENDIENTE_APROBACION { get; set; }

        [Required]
        public int LISTA_ESTADO_PENDIENTE_APROBACION { get; set; }

        [Required]
        public int RESPUESTA_TRAMITE { get; set; }

        [Required]
        public int REASIGNA_RESPUESTA_TRAMITE { get; set; }

        [Required]
        public int CAMBIA_FLUJO_TRABAJO { get; set; }

        [Required]
        public int GESTION_FLUJOS_TRABAJO { get; set; }

        [Required]
        public int REVERSA_RESPUESTA { get; set; }

        [Required]
        public int UTIL_PAGINACION { get; set; }

        [Required]
        public int COPIA_ESTRUCTURA_PRODUCION { get; set; }

        [Required]
        public int RELACIONA_EXPEDIENTE { get; set; }

        [Required]
        public int UTIL_ITER_PENDIENTE { get; set; }

        [Required]
        public int FIRMA_DIGITAL_DOCUMENTO_WF { get; set; }

        [Required]
        public int DEVOLVER_TAREA_WORKFLOW { get; set; }

        [Required]
        public int EXPORTA_GABINETE_WORKFLOW { get; set; }

        [Required]
        public int MASTER_ELIMINA_GABINETE_WORKFLOW { get; set; }

        [Required]
        public int REASIGNA_TAREA_WORKFLOW { get; set; }

        [Required]
        public int REASIGNA_TAREA_WORKFLOW_SII { get; set; }

        [Required]
        public int COPIA_DOCUMENTO_EXPEDIENTE { get; set; }

        [Required]
        public int WF_ACTUALIZA_INDICE_BATCH_WF { get; set; }

        [Required]
        public int UTIL_VISOR_EXPRESS { get; set; }

        [Required]
        public int UTIL_SAVE_DOCUMENT { get; set; }

        [Required]
        public int UTIL_GESTION_REASING_USER { get; set; }

        [Required]
        public int UTIL_ASIGNA_TAREA { get; set; }

        [Required]
        public int UTIL_VER_WF_RESTAURA_VERSION_DOCUMENTO_GABINETE { get; set; }

        [Required]
        public int UTIL_VER_WF_ELIMINA_VERSION_DOCUMENTO { get; set; }

        [Required]
        public int UTIL_VER_WF_REMPLAZA_VERSION_DOCUMENTO { get; set; }

        [Required]
        public int UTIL_SII_REGISTRO_TAREA_RUTA { get; set; }

        [Required]
        public int UTIL_SII_REGISTRO_TAREA_FLUJO { get; set; }

        [Required]
        public int UTIL_SII_GESTION_TAREA_RUE { get; set; }

        [Required]
        public int UTIL_SII_GESTION_TAREA_VIRTUAL { get; set; }

        [Required]
        public int UTIL_SII_GETION_TAREA { get; set; }

        [Required]
        public int UTIL_VER_WF_MASTER_REMPLAZA_VERSION_DOCUMENTO { get; set; }

        [Required]
        public int UTIL_CONSULTA_FJUJOS_TAREA { get; set; }

        [Required]
        public int UTIL_SII_MODULO_MIGRACION { get; set; }
        /// <summary>Permite cambiar tipología únicamente en el módulo de este perfil; 0 deniega.</summary>
        [Required]
        public int UTIL_WF_UPDATE_TIPOLOGIA { get; set; }

    }

}
