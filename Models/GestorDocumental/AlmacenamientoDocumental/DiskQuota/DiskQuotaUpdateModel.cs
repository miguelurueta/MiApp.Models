namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.DiskQuota
{
    public sealed class DiskQuotaUpdateModel
    {
        public int Disco { get; init; }
        public string NombreGabinete { get; init; } = string.Empty;
        public int NuevoNumeroImagenes { get; init; }
        public int NuevoNumPagCarp { get; init; }
    }
}
