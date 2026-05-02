using System;
using System.Collections.Generic;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class StoragePreindexResult
    {
        public bool Found { get; init; }
        public string? SourceFile { get; init; }
        public IReadOnlyList<string> Values { get; init; } = Array.Empty<string>();
    }
}