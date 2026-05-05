using System;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Inventario
{
    public sealed class InventarioDocumentalInsertModel
    {
        public int? RemitDestInternoId { get; init; }
        public int IdUsuarioGestion { get; init; }
        public DateTime FechaDocumento { get; init; }
        public int? IdAreaDepartamento { get; init; }
        public int? IdSerieDocumento { get; init; }
        public string? SerieDocumento { get; init; }
        public int? IdSubserieDocumento { get; init; }
        public string? SubserieDocumento { get; init; }
        public int? IdTipoDocumento { get; init; }
        public string? DescripcionTipoDocumento { get; init; }
        public string? FullTextDocumento { get; init; }
        public long IdDocumentoDocuarchiAlmacen { get; init; }
        public int EstadoDocumentoArchivo { get; init; }
        public string NombreGabinete { get; init; } = string.Empty;
        public int NumeroFolios { get; init; }
        public int? IdExpediente { get; init; }
        public string? Expediente { get; init; }
        public int? IdTipoExpediente { get; init; }
        public int? IdTipoUnidadConservacion { get; init; }
        public int? IdUnidadConservacion { get; init; }
        public int? IdClaseDocumento { get; init; }
        public string? ClaseDocumento { get; init; }
        public DateTime? FechaElaboracion { get; init; }
        public string? UnidadConserva { get; init; }
        public string? NombreAreaDepartamento { get; init; }
        public int? IdTipoUnidadDocumental { get; init; }
        public int IdEmpresaDocumento { get; init; }
        public string? RadicadoDocumento { get; init; }
        public string? SegundoNombreDocumento { get; init; }
        public int DocumentoProduccionDocumental { get; init; }
        public string Tamano { get; init; } = string.Empty;
        public string Formato { get; init; } = string.Empty;
    }
}

