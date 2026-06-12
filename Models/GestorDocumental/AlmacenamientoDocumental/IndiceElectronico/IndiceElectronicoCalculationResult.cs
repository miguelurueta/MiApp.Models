namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.IndiceElectronico
{
    public sealed class IndiceElectronicoCalculationResult
    {
        public required int NuevoOrden { get; init; }
        public required int PaginaInicial { get; init; }
        public required int PaginaFinal { get; init; }
        public required int NumeroFolios { get; init; }
    }
}
