namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload
{
    public sealed class StorageUploadInitResult
    {
        public string RutaTemporalId { get; init; } = string.Empty;
        public string ArchivoTemporalId { get; init; } = string.Empty;
        public int ChunkSizeBytes { get; init; }
        public string Estado { get; init; } = StorageTemporaryUploadState.InProgress;
    }
}
