namespace MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;

/// <summary>Identidad interna acreditada; el alias se vuelve a autorizar antes de recuperar y nunca se usa como conexión.</summary>
public sealed record IdentidadRecuperacionTipologia
{
    public Guid IdOperacion { get; init; }
    public string AliasDocumental { get; init; } = string.Empty;
    public string NombreGabinete { get; init; } = string.Empty;
    public long IdDocumento { get; init; }
    public long IdRegistroProduccionDocumental { get; init; }
    public int UsuarioId { get; init; }
    public string Contexto { get; init; } = string.Empty;
}

/// <summary>Fases de preparación; ninguna de ellas prueba por sí sola un commit SQL.</summary>
public enum EstadoRegistroDurableTipologia
{
    MaterialPreparado = 1,
    AuditoriaIdentificada = 2,
    FinalizadaConfirmada = 3,
    FinalizadaNoConfirmada = 4
}

/// <summary>Material operativo privado de un XML existente, con nombres relativos determinados por el servidor.</summary>
public sealed record ArchivoRecuperacionTipologia
{
    public long IdExpediente { get; init; }
    public long IdIndice { get; init; }
    public string RutaXml { get; init; } = string.Empty;
    public string HashOriginal { get; init; } = string.Empty;
    public string HashNuevo { get; init; } = string.Empty;
    public string RespaldoRelativo { get; init; } = string.Empty;
    public string TemporalRelativo { get; init; } = string.Empty;
}

/// <summary>Registro privado versionado, replicado por recurso para descubrir pendientes sin un directorio global.</summary>
/// <remarks>No contiene XML ni credenciales. Las rutas solo se aceptan al coincidir con recursos acreditados nuevamente en servidor.</remarks>
public sealed record ManifiestoRecuperacionTipologia
{
    public string Formato { get; init; } = "TIPDOC-XML-1";
    public IdentidadRecuperacionTipologia Identidad { get; init; } = new();
    public EstadoRegistroDurableTipologia Estado { get; init; }
    public ReferenciaAuditoriaTipologia? Auditoria { get; init; }
    public string? DescripcionTipologiaDestino { get; init; }
    public EstadoSqlRecuperacionTipologia? EstadoSql { get; init; }
    public IReadOnlyList<ArchivoRecuperacionTipologia> Archivos { get; init; } = [];
}
