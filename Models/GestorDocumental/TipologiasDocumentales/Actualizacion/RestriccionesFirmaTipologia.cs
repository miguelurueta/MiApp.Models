namespace MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;

/// <summary>Identifica el registro de firma sin consultar certificado, llave ni contenido del documento.</summary>
public sealed class RegistroFirmaTipologiaRow
{
    public long IdRegistro { get; init; }
    public long? IdCertificado { get; init; }
    public long? IdInventario { get; init; }
    public long? IdDocumento { get; init; }
    public string? NombreGabinete { get; init; }
    public long? IdVersion { get; init; }
}

/// <summary>Permite acreditar qué versión pertenece al documento y cuál representa el archivo actual.</summary>
public sealed class VersionFirmaTipologiaRow
{
    public long IdVersion { get; init; }
    public long IdDocumento { get; init; }
    public string? NombreGabinete { get; init; }
    public int? EstadoActivo { get; init; }
    public int? EstadoEliminado { get; init; }
    public int? EstadoFirmaDigital { get; init; }
}

/// <summary>Confirma solo la existencia del certificado referenciado, sin extraer datos de su titular o llaves.</summary>
public sealed class CertificadoFirmaTipologiaRow
{
    public long IdCertificado { get; init; }
}
