namespace MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;

/// <summary>Datos internos acreditados por el servidor para auditar una mutación, sin rutas físicas ni contenido XML.</summary>
public sealed record ContextoAuditoriaTipologia
{
    public Guid IdOperacion { get; init; }
    public int UsuarioId { get; init; }
    public string LoginUsuario { get; init; } = string.Empty;
    public string Contexto { get; init; } = string.Empty;
    public string Radicado { get; init; } = string.Empty;
    public long IdTareaWorkflow { get; init; }
    public long IdRutaWorkflow { get; init; }
    public DateTime FechaOperacion { get; init; }
}

/// <summary>Resultado todavía no confirmado: la referencia exacta se conserva antes de cambiar XML o decidir commit.</summary>
public sealed record ResultadoEscrituraTipologia
{
    public bool CambioAplicado { get; init; }
    public ReferenciaAuditoriaTipologia? Auditoria { get; init; }
}

/// <summary>Metadatos reales que impiden truncar valores o retirar mediante null en columnas incompatibles.</summary>
public sealed class ColumnaEscrituraTipologiaRow
{
    public string? Nombre { get; init; }
    public string? Tipo { get; init; }
    public string? TipoCompleto { get; init; }
    public string? AdmiteNull { get; init; }
    public long? LongitudMaxima { get; init; }
    public long? BytesMaximos { get; init; }
}

/// <summary>Proyección interna para verificar que la auditoría conserva exactamente los valores entregados al motor.</summary>
public sealed class AuditoriaEscrituraTipologiaRow
{
    public string? Descripcion { get; init; }
    public string? Usuario { get; init; }
    public DateTime? Fecha { get; init; }
    public string? Campos { get; init; }
    public string? Ip { get; init; }
    public string? Hora { get; init; }
    public string? Modulo { get; init; }
    public long IdDocumento { get; init; }
    public long? IdInventario { get; init; }
    public long? UsuarioId { get; init; }
    public string? Gabinete { get; init; }
    public string? Ruta { get; init; }
    public string? Radicado { get; init; }
    public long? IdTarea { get; init; }
    public long? IdRuta { get; init; }
    public string? Propietario { get; init; }
    public string? Tipologia { get; init; }
}
