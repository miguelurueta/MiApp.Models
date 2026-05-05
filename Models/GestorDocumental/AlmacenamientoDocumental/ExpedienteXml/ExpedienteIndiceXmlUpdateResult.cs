namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.ExpedienteXml
{
    public sealed class ExpedienteIndiceXmlUpdateResult
    {
        public bool Updated { get; init; }
        public string RutaArchivoXml { get; init; } = string.Empty;
        public string Estado { get; init; } = string.Empty;
    }
}
