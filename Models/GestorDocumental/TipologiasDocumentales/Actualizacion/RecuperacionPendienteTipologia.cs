namespace MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;

/// <summary>Ubicación de índices acreditada desde configuración SQL; no proviene del manifiesto ni de HTTP.</summary>
/// <param name="AliasDocumental">Alias configurado que acredita esta ubicación.</param>
/// <param name="DirectorioXml">Carpeta canónica por disco obtenida de configuración SQL.</param>
public sealed record UbicacionRecuperacionTipologia(string AliasDocumental, string DirectorioXml);

/// <summary>Referencia encontrada bajo una ubicación acreditada; el contenido sigue sin autorizar ninguna escritura.</summary>
/// <param name="RutaManifiesto">Ruta descubierta dentro de la ubicación, pendiente de contrastar con recursos reales.</param>
/// <param name="Manifiesto">Contenido estructuralmente válido, sin autoridad propia para recuperar.</param>
public sealed record CandidatoRecuperacionTipologia(string RutaManifiesto, ManifiestoRecuperacionTipologia Manifiesto);

/// <summary>Resultado operativo sin contenido documental, rutas ni causas privadas serializables.</summary>
public sealed record ResultadoBarridoRecuperacionTipologia
{
    public int Revisadas { get; init; }
    public int Recuperadas { get; init; }
    public int Pendientes { get; init; }
    [System.Text.Json.Serialization.JsonIgnore]
    public IReadOnlyList<Exception> FallosPrivados { get; init; } = [];
}
