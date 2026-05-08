using System;
using System.Collections.Generic;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload
{
    public sealed class StorageTemporaryUploadMetadata
    {
        public string RutaTemporalId { get; init; } = string.Empty;
        public string ArchivoTemporalId { get; init; } = string.Empty;
        public int UsuarioId { get; init; }
        public string NombreOriginal { get; init; } = string.Empty;
        public string Extension { get; init; } = string.Empty;
        public long TamanoBytesEsperado { get; init; }
        public long TamanoBytesRecibido { get; set; }
        public string? HashSha256Esperado { get; init; }
        public string? HashSha256Calculado { get; set; }
        public int NumeroChunks { get; init; }
        public string Estado { get; set; } = StorageTemporaryUploadState.InProgress;
        public DateTime CreatedAtUtc { get; init; }
        public DateTime UpdatedAtUtc { get; set; }
        public DateTime? CompletedAtUtc { get; set; }
        public List<int> ChunksRecibidos { get; set; } = new();
    }
}
