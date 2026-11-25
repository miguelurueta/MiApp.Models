namespace MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;

/// <summary>Valores reales del índice SQL que se conservarán para cambiar solo su tipología.</summary>
public sealed class IndiceExpedienteTipologiaRow
{
    public long IdIndice { get; init; }
    public long IdInventario { get; init; }
    public long? IdExpediente { get; init; }
    public string? TipologiaDocumental { get; init; }
}

/// <summary>Estado y aplicabilidad electrónica de un expediente asociado.</summary>
public sealed class DisponibilidadExpedienteTipologiaRow
{
    public long IdExpediente { get; init; }
    public int? Estado { get; init; }
    public int? EstadoElectronico { get; init; }
    public long? IdDisco { get; init; }
}

/// <summary>Configuración operativa del índice XML; permanece interna y no se publica en HTTP.</summary>
public sealed class RutaExpedienteTipologiaRow
{
    public long? Disco { get; init; }
    public string? Ruta { get; init; }
}

/// <summary>Asociación acreditada con su índice existente y ruta XML únicamente cuando corresponde.</summary>
public sealed class ExpedienteActualizacionTipologia
{
    public long IdExpediente { get; init; }
    public bool TieneVinculoDirecto { get; init; }
    public IndiceExpedienteTipologiaRow? Indice { get; init; }
    public bool AplicaXml { get; init; }
    public string? RutaXml { get; init; }
}
