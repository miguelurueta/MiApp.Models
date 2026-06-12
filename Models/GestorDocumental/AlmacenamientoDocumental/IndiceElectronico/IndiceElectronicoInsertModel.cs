using System;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.IndiceElectronico
{
    public sealed class IndiceElectronicoInsertModel
    {
        public required long IdRegistroProduccionDocumental { get; init; }
        public required int IdExpediente { get; init; }
        public required string NombreDocumento { get; init; }
        public required string TipologiaDocumental { get; init; }
        public required DateTime FechaDeclaracionDocumento { get; init; }
        public required DateTime FechaIncorporacionDocumento { get; init; }
        public required string ValorHuella { get; init; }
        public string FuncionResumen { get; init; } = "SHA256";
        public required int OrdenDocumentoExpedicion { get; init; }
        public required int PaginaInicial { get; init; }
        public required int PaginaFinal { get; init; }
        public string Formato { get; init; } = string.Empty;
        public string DimensionKb { get; init; } = string.Empty;
        public string Origen { get; init; } = string.Empty;
        public required string RutaDocumento { get; init; }
        public required int NumeroFolios { get; init; }
        public string SegundoNombre { get; init; } = string.Empty;
    }
}
