using System;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Enums;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.ExpedienteXml;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.DiskQuota
{
    public sealed class StoragePhysicalStatusModel
    {
        public required string RequestId { get; init; }
        public long IdAlmacen { get; init; }
        public string NombreArchivoFinal { get; init; } = string.Empty;
        public StorageDocumentState Estado { get; init; }
        public string? ErrorMessage { get; init; }
        public DateTime FechaActualizacion { get; init; }
        public ExpedienteIndiceXmlUpdateResult? ExpedienteIndiceXmlResult { get; init; }
        public string? InconsistenciaPostCommit { get; init; }
    }
}

