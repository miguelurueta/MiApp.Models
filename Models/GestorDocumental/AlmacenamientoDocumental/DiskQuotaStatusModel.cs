namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class DiskQuotaStatusModel
    {
        public int Disco { get; init; }
        public string NombreGabinete { get; init; } = string.Empty;
        public string EstadoDisco { get; init; } = string.Empty;
        public int NumeroImagenes { get; init; }
        public int NumPagCarp { get; init; }
    }
}
