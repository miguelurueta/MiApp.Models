namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders.Radicacion
{
    public sealed class RadicacionDocumentoOrigenResolution
    {
        public bool Found { get; init; }
        public string SourceName { get; init; } = string.Empty;
        public string? NombreGabineteOrigen { get; init; }
        public long? IdImagenOrigen { get; init; }
        public IReadOnlyList<string> Warnings { get; init; } = new List<string>();
        public string? ErrorCode { get; init; }
        public string? ErrorMessage { get; init; }

        public static RadicacionDocumentoOrigenResolution NotFound(
            string sourceName,
            params string[] warnings)
        {
            return new RadicacionDocumentoOrigenResolution
            {
                Found = false,
                SourceName = sourceName,
                Warnings = warnings
            };
        }
    }
}
