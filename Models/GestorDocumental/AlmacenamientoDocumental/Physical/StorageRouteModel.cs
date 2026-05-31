namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical
{
    public sealed class StorageRouteModel
    {
        public string NombreGabinete { get; init; } = string.Empty;
        public string RutaAlmacenamiento { get; init; } = string.Empty;
        public int? OrdenRuta { get; init; }
        public int? IdRuta { get; init; }
    }
}
