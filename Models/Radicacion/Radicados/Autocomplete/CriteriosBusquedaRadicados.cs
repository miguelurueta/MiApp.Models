using MiApp.Models.Models.Radicacion.ResolucionDocumental;
namespace MiApp.Models.Models.Radicacion.Radicados.Autocomplete;

/// <summary>Selección documental acreditada y criterio normalizado, exclusivo del backend.</summary>
public sealed class CriteriosBusquedaRadicados
{
    public required PlantillaDocumentalRadicacion Plantilla { get; init; }
    public required string TextoConsecutivo { get; init; }
    public int LimiteResultados { get; init; }
}
