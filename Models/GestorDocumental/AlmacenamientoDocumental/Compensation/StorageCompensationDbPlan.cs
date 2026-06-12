using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Compensation
{
    public sealed class StorageCompensationDbPlan
    {
        public required string RequestId { get; init; }
        public required string DefaultDbAlias { get; init; }
        public required string NombreGabinete { get; init; }
        public required long IdAlmacen { get; init; }
        public required int Disco { get; init; }
        public required int NumeroPaginasDocumento { get; init; }
        public required int PreviousFolderPages { get; init; }
        public required int NewFolderPages { get; init; }
        public long? IdRegistroProduccionDocumental { get; init; }
        public bool WorkflowLogInserted { get; init; }
        public int? IdExpediente { get; init; }
        public int? IdUnidadConservacion { get; init; }
        public ExpedienteUnidadLegacyResult? ExpedienteUnidadResult { get; init; }
    }
}
