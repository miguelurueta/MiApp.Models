using MiApp.Models.Models.Radicacion.ResolucionDocumental;
namespace MiApp.Models.Models.Radicacion.Radicados.Autocomplete;

/// <summary>Distingue coincidencias válidas, ausencia normal y fallo; la causa permanece en el diagnóstico servidor.</summary>
public sealed class ResultadoBusquedaRadicados
{
    public IReadOnlyList<SugerenciaDocumentalRadicado> Coincidencias { get; init; } = [];
    public MotivoResolucionDocumental Motivo { get; init; }
}
