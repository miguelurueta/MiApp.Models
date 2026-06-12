using System;
using System.Collections.Generic;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Gabinete
{
    public sealed class GabineteInsertModel
    {
        public required string NombreGabinete { get; init; }
        public required long IdAlmacen { get; init; }
        public required int Disco { get; init; }
        public required int Paginas { get; init; }
        public required int TipoDocumento { get; init; }
        public required int Carpeta { get; init; }
        public required string Usuario { get; init; }
        public required DateTime Fecha { get; init; }
        public required string Hora { get; init; }
        public required Dictionary<string, object?> CamposDinamicos { get; init; }
    }
}
