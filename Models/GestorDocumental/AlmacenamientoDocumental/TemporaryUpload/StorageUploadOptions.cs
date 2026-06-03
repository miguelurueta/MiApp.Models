namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload
{
    public sealed class StorageUploadOptions
    {
        public long MaxFileSizeBytes { get; init; } = 32212254720;
        public int ChunkSizeBytes { get; init; } = 10485760;
        public string[] AllowedExtensions { get; init; } =
        [
            ".pdf",
            ".tif",
            ".tiff",
            ".jpg",
            ".jpeg",
            ".png",
            ".bmp"
        ];
        public int TtlMinutes { get; init; } = 1440;
        public int CleanupIntervalMinutes { get; init; } = 60;
    }
}
