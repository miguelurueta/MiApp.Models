namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Identity
{
    public sealed class StorageIdentityModel
    {
        public long IdAlmacen { get; init; }
        public int Disco { get; init; }
        public int Carpeta { get; init; }
        public int NumeroPaginasCarpeta { get; init; }
    }
}