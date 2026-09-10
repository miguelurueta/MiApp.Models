namespace MiApp.Models.Models.GestorDocumental.ContextoDocumental
{
    public enum ContextoDocumentalResolutionSource
    {
        Radicacion = 1,
        Workflow = 2
    }

    public sealed class ContextoDocumentalResolutionRequest
    {
        public string Radicado { get; init; } = string.Empty;
        public ContextoDocumentalResolutionSource ResolutionSource { get; init; }
        public string? Tipo { get; init; }
        public int? IdRutaWorkflow { get; init; }
        public int? IdTareaWorkflow { get; init; }
        public int UsuarioId { get; init; }
        public string DefaultAlias { get; init; } = string.Empty;
        public string? DefaultWorkflowAlias { get; init; }
    }

    public sealed class ContextoDocumentalCandidate
    {
        public string Radicado { get; init; } = string.Empty;
        public string? Tipo { get; init; }
        public string NombreGabinete { get; init; } = string.Empty;
        public string CampoRadicado { get; init; } = string.Empty;
        public int? IdTareaWorkflow { get; init; }
        public string BusinessKey { get; init; } = string.Empty;
    }

    public static class ContextoDocumentalPolicyCatalog
    {
        public const string DocumentRelationField = "ENLASE";
        public const string ConsultaSourceModule = "CONSULTA";
        public const string ConsultaImplementationCode = "consulta";
        public const string ConsultaModuleName = "consulta";
        public const string DocumentsOnlyScope = "documentsOnly";

        public static bool IsDocumentRelationField(string? value) =>
            string.Equals(value?.Trim(), DocumentRelationField, StringComparison.OrdinalIgnoreCase);

        private static readonly HashSet<string> AllowedRadicadoFields =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "RADICADO",
                "ENLASE",
                // Nombres heredados verificados en instalaciones reales.
                "NUMERORADICA",
                "RECIBOCAJA"
            };

        public static bool IsAllowedRadicadoField(string? value) =>
            !string.IsNullOrWhiteSpace(value) && AllowedRadicadoFields.Contains(value.Trim());
    }
}
