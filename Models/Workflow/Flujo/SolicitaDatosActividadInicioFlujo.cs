namespace MiApp.Models.Models.Workflow.Flujo
{
    /// <summary>
    /// Representa la actividad de inicio asociada a un flujo workflow.
    /// </summary>
    public sealed class SolicitaDatosActividadInicioFlujo
    {
        public int IdRegistroActividadFlujoTrabajo { get; set; }
        public int IdActividadFlujoTrabajo { get; set; }
        public int IdUsuarioWorkflowFlujoTrabajo { get; set; }
    }
}
