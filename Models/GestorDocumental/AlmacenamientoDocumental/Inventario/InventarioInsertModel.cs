namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Inventario
{
    public sealed class InventarioInsertModel
    {
        public int IdUsuarioGestion { get; init; }
        public int IdEmpresa { get; init; }
        public string? Radicado { get; init; }
        public string? FullText { get; init; }
        public int NumeroFolios { get; init; }
        public long IdAlmacen { get; init; }
        public string NombreGabinete { get; init; } = string.Empty;
        public string Formato { get; init; } = string.Empty;
        public string Tamano { get; init; } = string.Empty;
    }
}
