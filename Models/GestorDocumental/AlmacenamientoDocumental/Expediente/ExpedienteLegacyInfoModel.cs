namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente
{
    public sealed class ExpedienteLegacyInfoModel
    {
        public int IdExpediente { get; init; }
        public int EstadoExpediente { get; init; }
        public int EstadoExpedienteElectronico { get; init; }
        public int NumeroDigitalizadoContenido { get; init; }
        public int NumeroElectronicoContenido { get; init; }
        public int OrdenIndice { get; init; }
        public int UltimaPaginaIndice { get; init; }
    }
}

