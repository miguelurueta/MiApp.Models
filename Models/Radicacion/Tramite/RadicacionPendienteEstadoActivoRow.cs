namespace MiApp.Models.Models.Radicacion.Tramite
{
    /// <summary>
    /// Proyeccion read-only para detectar el tramite activo estado 0 de radicacion.
    /// </summary>
    public sealed class RadicacionPendienteEstadoActivoRow
    {
        public long id_estado_radicado { get; set; }
        public long? id_radicado { get; set; }
        public string? consecutivo_radicado { get; set; }
        public long? id_tarea_workflow { get; set; }
        public int estado { get; set; }
        public string? remitente { get; set; }
        public int system_plantilla_radicado_id_Plantilla { get; set; }
        public int? tipo_plantilla_radicado { get; set; }
        public int? tipo_doc_entrante_id_Tipo_Doc_Entrante { get; set; }
        public string? tramite { get; set; }
        public long? id_gabinete { get; set; }
        public string? nombre_gabinete { get; set; }
        public long? id_tipo_tramite { get; set; }
        public string? nombre_tramite { get; set; }
        public int? id_ruta_workflow_configurada { get; set; }
        public int util_estado_pendiente_rad { get; set; }
        public int total_activos { get; set; }
    }
}
