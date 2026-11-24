namespace MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;

/// <summary>Clasificación resuelta en servidor, independiente del DTO publicado y de la clasificación actual del archivo.</summary>
public sealed record ClasificacionActualizacionTipologia
{
    public long? IdArea { get; init; }
    public string? NombreArea { get; init; }
    public long? IdSerie { get; init; }
    public string? NombreSerie { get; init; }
    public long? IdSubSerie { get; init; }
    public string? NombreSubSerie { get; init; }
    public long? IdTipologiaDocumental { get; init; }
    public string? DescripcionTipologia { get; init; }
}

/// <summary>Conserva la identidad interna y las restricciones de una sola regla acreditada del trámite/dirección.</summary>
public sealed class ReglaTipologiaAcreditada
{
    public long IdRegla { get; init; }
    public bool Unico { get; init; }
    public bool Obligatorio { get; init; }
    public ClasificacionActualizacionTipologia Clasificacion { get; init; } = new();
}

/// <summary>Proyección de las referencias y flags reales de ra_dig_tipos_docum_lista_chequeo.</summary>
public sealed class ReglaActualizacionTipologiaRow
{
    public long? IdRegla { get; init; }
    public long? IdSerie { get; init; }
    public long? IdTipologia { get; init; }
    public long? IdSubSerie { get; init; }
    public long? IdReferenciaSubSerie { get; init; }
    public int? Unico { get; init; }
    public int? Obligatorio { get; init; }
}

/// <summary>Proyección acotada de identidad, nombre y padre de los catálogos existentes.</summary>
public sealed class CatalogoActualizacionTipologiaRow
{
    public long? Id { get; init; }
    public long? IdPadre { get; init; }
    public string? Nombre { get; init; }
}
