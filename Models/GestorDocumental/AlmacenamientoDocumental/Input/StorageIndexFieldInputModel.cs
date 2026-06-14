namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input
{
    public sealed class StorageIndexFieldInputModel
    {
        public required string NombreCampo { get; init; }
        public string? Valor { get; init; }
        public bool EsObligatorio { get; init; }
    }
}
