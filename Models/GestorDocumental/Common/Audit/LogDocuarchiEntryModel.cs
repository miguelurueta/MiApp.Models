namespace MiApp.Models.Models.GestorDocumental.Common.Audit
{
    public sealed class LogDocuarchiEntryModel
    {
        public long IdTran { get; init; }
        public string DescOp { get; init; } = string.Empty;
        public string UserOper { get; init; } = string.Empty;
        public DateTime DateTrans { get; init; }
        public string RutDocu { get; init; } = string.Empty;
        public string ModuloRegistro { get; init; } = AuditModuleCatalog.Docuarchi;
        public string Gabinete { get; init; } = string.Empty;
        public string Campos { get; init; } = string.Empty;
        public string IpTrans { get; init; } = string.Empty;
        public string HoraRegistro { get; init; } = string.Empty;
        public string? Radicado { get; init; }
        public long IdTareaWorkflow { get; init; }
        public long IdRutaWorkflow { get; init; }
        public string? UserPropietario { get; init; }
        public string? TipologiaDocumental { get; init; }
    }
}
