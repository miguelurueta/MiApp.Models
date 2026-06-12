namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente
{
    public sealed class UnidadConservacionInfoModel
    {
        public required int IdUnidadConservacion { get; init; }
        public string CodigoUnico { get; init; } = string.Empty;
        public int EstadoUnidadConservacion { get; init; }
        public int NumeroFolioUnidadConservacion { get; init; }
    }
}
