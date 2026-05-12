namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class StorageExtensionClassificationModel
    {
        public string ExtensionNormalizada { get; init; } = string.Empty;
        public int EstadoNormal { get; init; }
        public int EstadoAdjunto { get; init; }
        public int EstadoLink { get; init; }
    }
}
