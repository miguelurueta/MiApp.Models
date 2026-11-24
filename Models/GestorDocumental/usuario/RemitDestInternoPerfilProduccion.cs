using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.GestorDocumental.usuario
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("remit_dest_interno_perfil_produccion")]
    public class RemitDestInternoPerfilProduccion
    {
        [Key]
        public int id_perfil_produccion { get; set; }

        [Required]
        public int remit_dest_interno_idremit_dest_interno { get; set; }

        [Required]
        public int Manager_Produccion { get; set; }

        [Required]
        public int Generar_Documento { get; set; }

        [Required]
        public int Anular_documento { get; set; }

        [Required]
        public int Eliminar_documento { get; set; }

        [Required]
        public int Almacenar_Documento { get; set; }

        [Required]
        public int Radicar_enviar_documento { get; set; }

        [Required]
        public int MANAGER_CONFIGURACION { get; set; }

        [Required]
        public int MANAGER_GESTION { get; set; }

        [Required]
        public int REGISTRA_UNIDAD_CONSERVACION { get; set; }

        [Required]
        public int EDITA_UNIDAD_CONSERVACION { get; set; }

        [Required]
        public int ELIMINA_UNIDAD_CONSERVACION { get; set; }

        [Required]
        public int ARCHIVA_UNIDAD_CONSERVACION { get; set; }

        [Required]
        public int APLICATRD_UNIDAD_CONSERVACION { get; set; }

        [Required]
        public int TRANSLADO_UNIDAD_CONSERVACION { get; set; }

        [Required]
        public int REGISTRA_EXPEDIENTES { get; set; }

        [Required]
        public int EDITA_EXPEDIENTES { get; set; }

        [Required]
        public int ELIMINA_EXPEDIENTES { get; set; }

        [Required]
        public int ARCHIVA_EXPEDIENTES { get; set; }

        [Required]
        public int APLICATRD_EXPEDIENTES { get; set; }

        [Required]
        public int TRANSLADO_EXPEDIENTES { get; set; }

        [Required]
        public int REGISTRA_DOCUMENTOS { get; set; }

        [Required]
        public int EDITA_DOCUMENTOS { get; set; }

        [Required]
        public int ELIMINA_DOCUMENTOS { get; set; }

        [Required]
        public int ARCHIVA_DOCUMENTOS { get; set; }

        [Required]
        public int APLICATRD_DOCUMENTOS { get; set; }

        [Required]
        public int TRANSLADO_DOCUMENTOS { get; set; }

        [Required]
        public int PRESTAMO_ARCHIVO { get; set; }

        [Required]
        public int CLASIFICA_DOCUMENTOS { get; set; }

        [Required]
        public int ASIGNA_UNIDAD_CONSERVACION_DOCUMENTOS { get; set; }

        [Required]
        public int ASIGNA_EXPEDIENTE_DOCUMENTOS { get; set; }

        [Required]
        public int SELECCIONA_CLASE_DOCUMENTOS { get; set; }

        [Required]
        public int CLASIFICA_UNIDAD_CONSERVACION { get; set; }

        [Required]
        public int CLASIFICA_EXPEDIENTES { get; set; }

        [Required]
        public int PERFIL_USUARIO_MENSAJERIA { get; set; }

        [Required]
        public int ADMINISTRACION_ORGANICA { get; set; }

        [Required]
        public int ADMINISTRACION_ESTRUCTURA_ARCHIVO { get; set; }

        [Required]
        public int ADMINISTRACION_TRD { get; set; }

        [Required]
        public int ADMINISTRACION_TVD { get; set; }

        [Required]
        public int ADMINISTRACION_CCD { get; set; }

        [Required]
        public int PRODUCCION_MANAGER { get; set; }

        [Required]
        public int GESTION_FISICA { get; set; }

        [Required]
        public int GESTION_EXPEDIENTE { get; set; }

        [Required]
        public int GESTION_UNIDAD_CONSERVACION { get; set; }

        [Required]
        public int CONSULTA_EXPEDIENTE { get; set; }

        [Required]
        public int CONSULTA_CUADRO_CLASIFICACION { get; set; }

        [Required]
        public int CONSULTA_TABLA_RETENCION { get; set; }

        [Required]
        public int ADMINISTRACION_INSTRUMENTO { get; set; }

        [Required]
        public int FIRMA_DIGITAL_DOCUMENTO_GD { get; set; }

        [Required]
        public int Radicar_enviar_documento_master_interno { get; set; }

        [Required]
        public int UTIL_VISOR_EXPRESS_PRODUCION { get; set; }

        [Required]
        public int UTIL_VISOR_EXPRESS_APROBACION { get; set; }

        [Required]
        public int UTIL_VISOR_EXPRESS_EXPEDIENTE { get; set; }

        [Required]
        public int UTIL_VISOR_EXPRESS_CONSULTAS { get; set; }

        [Required]
        public int UTIL_VISOR_EXPRESS_DOCUARCHI { get; set; }

        [Required]
        public int UTIL_MODULO_CONSULTA_MIGRA_FORMATO_ARCHIVO { get; set; }

        [Required]
        public int UTIL_MODULO_MIGRA_FORMATO_ARCHIVO { get; set; }

        [Required]
        public int UTIL_MIGRA_FORMATO_ARCHIVO { get; set; }

        [Required]
        public int UTIL_MIGRA_LOAD_FORMATO_ARCHIVO { get; set; }

        [Required]
        public int UTIL_MIGRA_REMPLAZA_VERSION_DOCUMENTO { get; set; }

        [Required]
        public int UTIL_MIG_AUTO_VINCULA_DOC_EXPEDIENTE { get; set; }

        [Required]
        public int UTIL_MIGRA_UPDATE_TIPOLOGIA { get; set; }

        [Required]
        public int UTIL_MIGRA_UPDATE_INDICE_BATCH { get; set; }

        [Required]
        public int UTIL_VER_MIG_RESTAURA_VERSION_DOCUMENTO_GABINETE { get; set; }

        [Required]
        public int UTIL_VER_PR_RESTAURA_VERSION_DOCUMENTO_GABINETE { get; set; }

        [Required]
        public int UTIL_VER_DA_RESTAURA_VERSION_DOCUMENTO_GABINETE { get; set; }

        [Required]
        public int UTIL_VER_RA_RESTAURA_VERSION_DOCUMENTO_GABINETE { get; set; }

        [Required]
        public int UTIL_VER_COR_RESTAURA_VERSION_DOCUMENTO_GABINETE { get; set; }

        [Required]
        public int UTIL_VER_MASTER_RESTAURA_VERSION_DOCUMENTO_GABINETE { get; set; }

        [Required]
        public int UTIL_VER_MIG_ELIMINA_VERSION_DOCUMENTO { get; set; }

        [Required]
        public int UTIL_VER_PR_ELIMINA_VERSION_DOCUMENTO { get; set; }

        [Required]
        public int UTIL_VER_DA_ELIMINA_VERSION_DOCUMENTO { get; set; }

        [Required]
        public int UTIL_VER_RA_ELIMINA_VERSION_DOCUMENTO { get; set; }

        [Required]
        public int UTIL_VER_COR_ELIMINA_VERSION_DOCUMENTO { get; set; }

        [Required]
        public int UTIL_VER_CON_MIGRA_ELIMINA_VERSION_DOCUMENTO { get; set; }

        [Required]
        public int UTIL_VER_MASTER_ELIMINA_VERSION_DOCUMENTO { get; set; }

        [Required]
        public int UTIL_VER_MIG_REMPLAZA_VERSION_DOCUMENTO { get; set; }

        [Required]
        public int UTIL_VER_PR_REMPLAZA_VERSION_DOCUMENTO { get; set; }

        [Required]
        public int UTIL_VER_DA_REMPLAZA_VERSION_DOCUMENTO { get; set; }

        [Required]
        public int UTIL_VER_RA_REMPLAZA_VERSION_DOCUMENTO { get; set; }

        [Required]
        public int UTIL_VER_COR_REMPLAZA_VERSION_DOCUMENTO { get; set; }

        [Required]
        public int UTIL_VER_MASTER_REMPLAZA_VERSION_DOCUMENTO { get; set; }

        [Required]
        public int UTIL_FIR_MASTER_ELIMINA_DOCUMENTO { get; set; }

        [Required]
        public int UTIL_FIR_MASTER_ELIMINA_REGISTRO_FIRMA { get; set; }

        [Required]
        public int UTILGCOROptionHCarchivaTramite { get; set; }

        [Required]
        public int UTIL_GCOR_CTX_HIST_INDEX_ESTADO { get; set; }

        [Required]
        public int UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR { get; set; }

        [Required]
        public int UTIL_GCOR_CTX_HIST_INDEX_OPERAR { get; set; }
        /// <summary>Permite cambiar tipología únicamente en el módulo de este perfil; 0 deniega.</summary>
        [Required]
        public int UTIL_PR_UPDATE_TIPOLOGIA { get; set; }

    }



}
