namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente
{
    public sealed class ExpedienteUnidadLegacyPlan
    {
        public bool TieneExpediente { get; init; }
        public bool TieneUnidadConservacion { get; init; }
        public int? IdExpediente { get; init; }
        public int? IdUnidadConservacion { get; init; }
        public int? IdClaseDocumento { get; init; }
        public int NumeroFolios { get; init; }
        public int? IdTipoUnidadDocumental { get; init; }
        public UnidadConservaTipoEnum UnidadConservaTipo { get; init; }
    }
}

