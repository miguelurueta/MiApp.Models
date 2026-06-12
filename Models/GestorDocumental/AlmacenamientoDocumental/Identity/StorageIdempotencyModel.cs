using System;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Enums;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Identity
{
    public sealed class StorageIdempotencyModel
    {
        public required string RequestId { get; init; }
        public int UsuarioId { get; init; }
        public string NombreGabinete { get; init; } = string.Empty;
        public StorageDocumentState Estado { get; init; }
        public long? IdAlmacen { get; init; }
        public DateTime FechaCreacion { get; init; }
    }
}