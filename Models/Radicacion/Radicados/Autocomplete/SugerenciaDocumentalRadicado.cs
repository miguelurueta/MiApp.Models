namespace MiApp.Models.Models.Radicacion.Radicados.Autocomplete;

/// <summary>Proyección interna con identidad de tabla documental y controles de integridad del lote.</summary>
public sealed class SugerenciaDocumentalRadicado
{
    public long IdDocumento { get; set; }
    public int IdPlantilla { get; set; }
    public string ConsecutivoRadicado { get; set; } = string.Empty;
    public string? AsuntoDocumental { get; set; }
    public string? RemitenteDocumental { get; set; }
    public DateTime? FechaRadicacion { get; set; }
    public long CantidadIdentidades { get; set; }
    public long CantidadReferencias { get; set; }
    public long ReferenciasConcordantes { get; set; }
}
