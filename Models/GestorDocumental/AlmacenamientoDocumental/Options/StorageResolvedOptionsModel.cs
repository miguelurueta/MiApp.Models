namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Options
{
    public sealed class StorageResolvedOptionsModel
    {
        public string NombreGabinete { get; init; } = string.Empty;
        public bool AplicaInventarioDocumental { get; init; }
        public bool AplicaTrd { get; init; }
        public bool AplicaUnidadConservacion { get; init; }
    }
}
