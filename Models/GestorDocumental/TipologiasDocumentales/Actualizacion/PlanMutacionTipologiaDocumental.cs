namespace MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;

/// <summary>Distingue variantes determinadas por el servidor; no forma parte de la petición HTTP.</summary>
public enum ModoMutacionTipologiaDocumental
{
    AplicarClasificacionRegla,
    CambiarSoloTipologia,
    RetirarTipologia
}

/// <summary>Conserva identidades y valores leídos bajo la transacción, sin reconstruir registros ausentes.</summary>
public sealed record EstadoDocumentoActualizacionTipologia
{
    public long IdDocumento { get; init; }
    public long IdRegistroProduccionDocumental { get; init; }
    public string NombreGabinete { get; init; } = string.Empty;
    /// <summary>Indica si el esquema acreditado almacena NOMBREAREA; false conserva su ausencia física sin agregar columnas.</summary>
    public bool GabineteIncluyeNombreArea { get; init; } = true;
    public ClasificacionActualizacionTipologia Gabinete { get; init; } = new();
    public ClasificacionActualizacionTipologia Inventario { get; init; } = new();
}

/// <summary>Expresa exclusivamente el delta SQL previsto; no acredita restricciones, XML ni commit.</summary>
public sealed record PlanMutacionTipologiaDocumental
{
    public EstadoDocumentoActualizacionTipologia Anterior { get; init; } = new();
    public ClasificacionActualizacionTipologia GabineteDestino { get; init; } = new();
    public ClasificacionActualizacionTipologia InventarioDestino { get; init; } = new();
    public ModoMutacionTipologiaDocumental Modo { get; init; }
    public long? IdRegla { get; init; }
    public bool RequiereCambioSql { get; init; }
}
