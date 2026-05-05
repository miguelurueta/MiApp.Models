namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Inventario
{
    public sealed class InventarioDocumentalBuildResult
    {
        public bool ShouldInsert { get; init; }
        public InventarioDocumentalInsertModel? Model { get; init; }
    }
}

