namespace MiApp.Models.Models.Workflow.RutaTrabajo
{
    /// <summary>
    /// Representa un registro de existencia de radicado dentro de una tabla de ruta workflow.
    /// </summary>
    public sealed class SolicitaExistenciaRadicadoRutaWorkflow
    {
        public string Radicado { get; set; } = string.Empty;
        public long IdTareaWorkflow { get; set; }
        public string EstadoExistenciaRadicado { get; set; } = "NO";
    }
}
