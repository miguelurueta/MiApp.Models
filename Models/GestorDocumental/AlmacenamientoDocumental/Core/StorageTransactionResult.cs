using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Identity;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta;
using System;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Enums;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core
{
    public sealed class StorageTransactionResult
    {
        public long IdAlmacen { get; init; }
        public required StorageIdentityReservationResult IdentityReservation { get; init; }
        public long? IdRegistroProduccionDocumental { get; init; }
        public bool Success { get; init; }
        public StorageDocumentState Estado { get; init; }
        public string RequestId { get; init; } = string.Empty;
        public DateTime FechaEjecucion { get; init; }
        public long DuracionMs { get; init; }
        public bool DiskUsageUpdated { get; init; }
        public bool WorkflowLogInserted { get; init; }
        public ExpedienteUnidadLegacyResult? ExpedienteUnidadResult { get; init; }
        public StorageAnexoRespuestaMutationReport? AnexoRespuestaMutationReport { get; init; }
    }
}
