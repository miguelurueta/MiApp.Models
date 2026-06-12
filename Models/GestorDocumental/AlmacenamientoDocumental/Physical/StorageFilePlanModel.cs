using System.Collections.Generic;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical
{
    public sealed class StorageFilePlanModel
    {
        public required string StorageRoot { get; init; }
        public required string RutaFinal { get; init; }
        public required string NombreArchivoPrincipal { get; init; }
        public required string NombreXml { get; init; }
        public required string SegundoNombreDocumental { get; init; }
        public required List<string> ArchivosOrigen { get; init; }
    }
}
