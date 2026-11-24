using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Radicacion.Usuario
{
    [Table("perfilar_usuario_radicador")]
    public class PerfilarUsuarioRadicador
    {
        [Key]
        public int Usuario_Radicador_id_usuario { get; set; }

        [Required]
        public int Permiso_Radicado { get; set; }

        [Required]
        public int Permiso_Adicionar_Dest_Interno { get; set; }

        [Required]
        public int Permiso_Consulta { get; set; }

        [Required]
        public int Permiso_Eidta_Radicado { get; set; }

        [Required]
        public int Permiso_Elimina_Radicado { get; set; }

        [Required]
        public int Permiso_Generar_Guia { get; set; }

        [Required]
        public int Permiso_Imprimir_Guia { get; set; }

        [Required]
        public int Permiso_Eliminar_Guia { get; set; }

        [Required]
        public int Permiso_Editar_Guia { get; set; }

        [Required]
        public int Permiso_Gestion_Respuesta { get; set; }

        [Required]
        public int Permiso_Gestion_Correspondencia { get; set; }

        [Required]
        public int Permiso_Gestion_Reportes { get; set; }

        [Required]
        public int Permiso_remision_correspondencia_interna { get; set; }

        [Required]
        public int Permiso_Gestion_Correspondencia_Simple { get; set; }

        [Required]
        public int PermisoHistorialCorrespodencia { get; set; }

        [Required]
        public int PermisoCorrespodenciaArchiva { get; set; }

        [Required]
        public int PermisoCorrespodenciaReversa { get; set; }

        [Required]
        public int PermisoCorrespodenciaReasignar { get; set; }

        [Required]
        public int PermisoControlCorrespodenciaReversa { get; set; }

        [Required]
        public int PermisoControlCorrespodenciaReasigna { get; set; }

        [Required]
        public int PermisoControlCorrespodencia { get; set; }

        [Required]
        public int PermisoControlCorrespodenciaArchiva { get; set; }

        [Required]
        public int PermisoRadicacionInterna { get; set; }

        [Required]
        public int PermisoRadicacionInternaAnombreTercero { get; set; }

        [Required]
        public int PermisoRadicacionInternaAddTercero { get; set; }

        [Required]
        public int PermisoRadicacionInternaEDTercero { get; set; }

        [Required]
        public int PermisoRadicacionInternaDelTercero { get; set; }

        [Required]
        public int PermisoRadicacionInternaEditaRadicado { get; set; }

        [Required]
        public int PermisoRadicacionInternaEditaRsdicadoTipoTramite { get; set; }

        [Required]
        public int PermisoRadicacionInternaEditaDocumetoRadicado { get; set; }

        [Required]
        public int PermisoRadicacionInternaConsulta { get; set; }
        [Required]
        public int RaPermisoIprimeRadicado { get; set; }
        /// <summary>Permite cambiar tipología únicamente en el módulo de este perfil; 0 deniega.</summary>
        [Required]
        public int UTIL_RA_UPDATE_TIPOLOGIA { get; set; }

    }

}
