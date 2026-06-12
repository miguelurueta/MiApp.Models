using System.Collections.Generic;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Xml
{
    public sealed class StorageXmlModel
    {
        public required long IdAlmacen { get; init; }
        public required int Disco { get; init; }
        public required int Carpeta { get; init; }
        public required int Paginas { get; init; }
        public required string Usuario { get; init; }
        public required Dictionary<string, string?> Metadata { get; init; }
    }
}