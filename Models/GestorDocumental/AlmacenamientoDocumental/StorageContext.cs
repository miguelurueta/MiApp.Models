using System;
using System.Collections.Generic;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class StorageContext
    {
        public required string DefaultDbAlias { get; init; }
        public required string Usuario { get; init; }
        public required int UsuarioId { get; init; }
        public required string RequestId { get; init; }
        public required string NombreGabinete { get; init; }
        public required string RutaTemporalId { get; init; }
        public required string NombreDocumento { get; init; }
        public required IReadOnlyList<string> ArchivosTemporales { get; init; }
        public AlmacenarDocumentoCommand? Command { get; set; }
        public IReadOnlyList<string> PreindexValues { get; set; } = Array.Empty<string>();
        public IReadOnlyList<GabineteFieldMetadata> GabineteFieldsMetadata { get; set; } = Array.Empty<GabineteFieldMetadata>();
        public StorageOptionsModel? ResolvedOptions { get; set; }
    }
}

