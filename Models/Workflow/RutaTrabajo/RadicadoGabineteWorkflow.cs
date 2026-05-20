namespace MiApp.Models.Models.Workflow.RutaTrabajo
{
    /// <summary>
    /// Modelo interno para la resolución de metadatos de gabinete asociados a un documento workflow.
    /// </summary>
    public sealed class RadicadoGabineteWorkflow
    {
        public string Radicado { get; set; } = string.Empty;
        public long IdTareaWorkflow { get; set; }
        public long IdGabinete { get; set; }
        public string NombreGabinete { get; set; } = string.Empty;
        public string EstadoExistenciaRadicado { get; set; } = "NO";
    }
}

