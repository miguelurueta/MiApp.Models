namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input
{
    public sealed class StorageInventoryInputModel
    {
        public int IdUsuarioGestion { get; init; }
        public int IdEmpresa { get; init; }
        public string? Radicado { get; init; }
        public string? FechaElaboracion { get; init; }
        public string? SegundoNombreDocumento { get; init; }
    }
}
