using System;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.ExpedienteXml
{
    public sealed class ExpedienteIndiceXmlDocumentModel
    {
        public long IdRegistroProduccionDocumental { get; init; }
        public long IdAlmacen { get; init; }
        public int IdExpediente { get; init; }
        public string NombreDocumento { get; init; } = string.Empty;
        public string SegundoNombreDocumento { get; init; } = string.Empty;
        public string TipologiaDocumental { get; init; } = string.Empty;
        public DateTime FechaDeclaracionDocumento { get; init; }
        public DateTime FechaIncorporacionDocumento { get; init; }
        public string ValorHuella { get; init; } = string.Empty;
        public string FuncionResumen { get; init; } = "SHA256";
        public int OrdenDocumentoExpediente { get; init; }
        public int PaginaInicial { get; init; }
        public int PaginaFinal { get; init; }
        public string Formato { get; init; } = string.Empty;
        public string Tamano { get; init; } = string.Empty;
        public string RutaDocumento { get; init; } = string.Empty;
        public int NumeroFolios { get; init; }
        public int? Origen { get; init; }
    }
}
