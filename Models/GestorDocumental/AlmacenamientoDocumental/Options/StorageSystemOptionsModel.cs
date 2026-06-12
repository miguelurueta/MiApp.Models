namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Options
{
    public sealed class StorageSystemOptionsModel
    {
        public string NombreGabinete { get; init; } = string.Empty;
        public int AplicaInventarioDocumental { get; init; }
        public int AplicaTablaRetencion { get; init; }
        public int AplicaUnidadConservacion { get; init; }
    }
}
