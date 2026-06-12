using System;
using MiApp.Models.Models.GestorDocumental.Common.Audit;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Workflow
{
    public sealed class WorkflowStorageLogModel
    {
        public long IdTran { get; init; }
        public string DescOp { get; init; } = "Registra";
        public string UserOper { get; init; } = string.Empty;
        public DateTime DateTrans { get; init; }
        public string RutDocu { get; init; } = string.Empty;
        public string ModuloRegistro { get; init; } = AuditModuleCatalog.Workflow;
        public string Gabinete { get; init; } = string.Empty;
        public string Campos { get; init; } = string.Empty;
        public string IpTrans { get; init; } = string.Empty;
        public string HoraRegistro { get; init; } = string.Empty;
        public string? Radicado { get; init; }
        public long IdTareaWorkflow { get; init; }
        public int IdRutaWorkflow { get; init; }
        public string UserPropietario { get; init; } = string.Empty;
        public string? TipologiaDocumental { get; init; }
    }
}
