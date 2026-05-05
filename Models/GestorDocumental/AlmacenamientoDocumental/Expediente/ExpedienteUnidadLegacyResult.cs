namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente
{
    public sealed class ExpedienteUnidadLegacyResult
    {
        public bool Ejecutado { get; init; }
        public bool TieneExpediente { get; init; }
        public bool TieneUnidadConservacion { get; init; }
        public int? IdTipoUnidadDocumental { get; init; }
        public int? EstadoExpedienteElectronico { get; init; }
        public int NumeroFolios { get; init; }
        public UnidadConservaTipoEnum UnidadConservaTipo { get; init; }
    }
}

