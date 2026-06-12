namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.DiskQuota
{
    public sealed class DiskQuotaStatusModel
    {
        public int Disco { get; init; }
        public string NombreGabinete { get; init; } = string.Empty;
        public int NumeroImagenes { get; init; }
        public bool NumeroImagenesIsNull { get; init; }
        public int NumPagCarp { get; init; }
    }
}
