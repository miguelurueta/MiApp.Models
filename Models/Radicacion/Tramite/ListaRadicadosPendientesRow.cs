using System;

namespace MiApp.Models.Models.Radicacion.Tramite
{
    /// <summary>
    /// Proyeccion read-only para el listado moderno de pendientes de radicacion.
    /// </summary>
    public sealed class ListaRadicadosPendientesRow
    {
        public long id_estado_radicado { get; set; }
        public string consecutivo_radicado { get; set; } = string.Empty;
        public string remitente { get; set; } = string.Empty;
        public string tramite { get; set; } = string.Empty;
        public DateTime fecha_registro { get; set; }
        public long id_tarea_workflow { get; set; }
    }
}
