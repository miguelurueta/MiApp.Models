namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente
{
    public sealed class ExpedienteInfoModel
    {
        public required int IdExpediente { get; init; }
        public int? IdUnidadConservacion { get; init; }
        public int EstadoExpediente { get; init; }
        public int EstadoExpedienteElectronico { get; init; }
        public int NumeroFoliosContenidos { get; init; }
        public int OrdenIndice { get; init; }
        public int UltimaPaginaIndice { get; init; }
        public string CodigoUnico { get; init; } = string.Empty;
    }
}
