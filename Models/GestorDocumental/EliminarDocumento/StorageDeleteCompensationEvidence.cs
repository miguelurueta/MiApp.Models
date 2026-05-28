using System;
using System.Collections.Generic;

namespace MiApp.Models.Models.GestorDocumental.EliminarDocumento
{
    public sealed class StorageDeleteCompensationEvidence
    {
        public string RequestId { get; init; } = string.Empty;
        public long IdAlmacen { get; init; }
        public string NombreGabinete { get; init; } = string.Empty;
        public string SourceModule { get; init; } = string.Empty;
        public string ErrorCode { get; init; } = string.Empty;
        public long? IdRegistroProduccionDocumental { get; init; }
        public IReadOnlyCollection<string> FailedFiles { get; init; } = Array.Empty<string>();
        public DateTime TimestampUtc { get; init; } = DateTime.UtcNow;
    }
}
