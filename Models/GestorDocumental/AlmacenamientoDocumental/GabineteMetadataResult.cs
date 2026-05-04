using System.Collections.Generic;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class GabineteMetadataResult
    {
        public required List<GabineteFieldMetadata> Campos { get; init; }
    }
}
