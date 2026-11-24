namespace MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;

/// <summary>Proyección común de valores persistidos; conserva null y nombres sin normalización destructiva.</summary>
public class ClasificacionPersistidaTipologiaRow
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

/// <summary>Valores actuales del registro del documento, sin contenido binario ni ruta física.</summary>
public sealed class DocumentoGabineteTipologiaRow : ClasificacionPersistidaTipologiaRow
{
    public long IdDocumento { get; init; }
    public string? Radicado { get; init; }
    public int? EstadoFirmaDigital { get; init; }
}

/// <summary>Inventario existente vinculado al documento/gabinete y sus indicadores de validez.</summary>
public sealed class InventarioDocumentoTipologiaRow : ClasificacionPersistidaTipologiaRow
{
    public long IdRegistroProduccionDocumental { get; init; }
    public long IdDocumento { get; init; }
    public string? NombreGabinete { get; init; }
    public long? IdExpedienteDirecto { get; init; }
    public int? EstadoFirmaDigital { get; init; }
    public int? EstadoEliminaProduccion { get; init; }
    public int? EstadoErrorAlmacenamiento { get; init; }
}

/// <summary>Metadatos reales necesarios para validar el gabinete y los límites de sus futuras escrituras.</summary>
public sealed class ColumnaGabineteTipologiaRow
{
    public string? Nombre { get; init; }
    public string? Tipo { get; init; }
    public string? AdmiteNull { get; init; }
    public long? LongitudMaxima { get; init; }
}

/// <summary>Identidad registrada de un gabinete por su nombre físico único en system1.</summary>
public sealed class GabineteRegistradoTipologiaRow
{
    public long Id { get; init; }
    public string? Nombre { get; init; }
}

/// <summary>Motor físico informado por information_schema para exigir comportamiento transaccional.</summary>
public sealed class MotorTablaTipologiaRow
{
    public string? Motor { get; init; }
}

/// <summary>Reúne dos registros existentes y metadatos acreditados; no autoriza por sí solo al actor.</summary>
public sealed class DocumentoInventarioTipologia
{
    public string NombreGabinete { get; init; } = string.Empty;
    public long IdGabinete { get; init; }
    public DocumentoGabineteTipologiaRow Documento { get; init; } = new();
    public InventarioDocumentoTipologiaRow Inventario { get; init; } = new();
    public IReadOnlyDictionary<string, ColumnaGabineteTipologiaRow> Columnas { get; init; }
        = new Dictionary<string, ColumnaGabineteTipologiaRow>();
}
