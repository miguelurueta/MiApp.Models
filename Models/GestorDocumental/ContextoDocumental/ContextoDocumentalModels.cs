namespace MiApp.Models.Models.GestorDocumental.ContextoDocumental
{
    public enum ContextoDocumentalResolutionSource
    {
        Radicacion = 1,
        Workflow = 2,
        Produccion = 3,
        Docuarchi = 4,
        Migracion = 5
    }

    /// <summary>Referencias técnicas del origen, sin datos de autorización del cliente.</summary>
    /// <param name="NombreGabinete">Gabinete seleccionado o redundancia a contrastar.</param>
    /// <param name="IdDocumento">Documento dentro del gabinete, sin significado de permiso.</param>
    /// <param name="IdRegistroProduccionDocumental">Registro unsigned de Producción como cadena decimal.</param>
    /// <param name="IdRegistroMigracion">Registro unsigned de Migración como cadena decimal.</param>
    /// <param name="IdExpediente">Referencia del contexto de Producción, validado por su módulo.</param>
    public sealed record ReferenciaOrigenDocumental(
        string? NombreGabinete = null, long? IdDocumento = null,
        string? IdRegistroProduccionDocumental = null, string? IdRegistroMigracion = null,
        int? IdExpediente = null);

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
        public ReferenciaOrigenDocumental? ReferenciaOrigen { get; init; }
        public string[]? CamposGabinete { get; init; }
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
