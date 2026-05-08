using System.Collections.Generic;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload
{
    public sealed class StorageUploadStatusResult
    {
        public string Estado { get; init; } = StorageTemporaryUploadState.InProgress;
        public List<int> ChunksRecibidos { get; init; } = new();
        public List<int> ChunksPendientes { get; init; } = new();
        public long TamanoRecibidoBytes { get; init; }
    }
}
