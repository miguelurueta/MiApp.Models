namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical
{
    public sealed class StoragePhysicalPathModel
    {
        public string StorageRoot { get; init; } = string.Empty;
        public string NombreGabinete { get; init; } = string.Empty;
        public int Disco { get; init; }
        public int Carpeta { get; init; }
        public string RutaGabineteDisco { get; init; } = string.Empty;
        public string CarpetaLegacy { get; init; } = string.Empty;
        public string RutaFinal { get; init; } = string.Empty;
    }
}
