namespace MiApp.Models.Models.Radicacion.PlantillaRadicado;

/// <summary>
/// Identifica la dirección documental que el backend exige al seleccionar una plantilla operativa.
/// El valor cero no representa una dirección válida y debe rechazarse al consultar.
/// </summary>
public enum DireccionPlantillaRadicacion
{
    /// <summary>Radicación recibida en el flujo entrante.</summary>
    Entrante = 1,

    /// <summary>Radicación emitida; su selección interna no implementa el flujo saliente.</summary>
    Saliente = 2
}
