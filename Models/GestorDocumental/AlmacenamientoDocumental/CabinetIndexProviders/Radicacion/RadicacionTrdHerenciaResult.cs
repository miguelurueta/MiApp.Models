using System;
using System.Collections.Generic;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders.Radicacion
{
    public sealed class RadicacionTrdHerenciaResult
    {
        public RadicacionCabinetIndexSourceStatus Status { get; init; }
        public bool Found => Status == RadicacionCabinetIndexSourceStatus.Found;
        public string SourceName { get; init; } = "expediente";
        public long? IdExpediente { get; init; }
        public int? IdTipoExpediente { get; init; }
        public int? IdTipoUnidadDocumental { get; init; }
        public string? Expediente { get; init; }
        public int? IdArea { get; init; }
        public int? IdSerie { get; init; }
        public int? IdSubSerie { get; init; }
        public string? NombreArea { get; init; }
        public string? NombreSerie { get; init; }
        public string? NombreSubSerie { get; init; }
        public IReadOnlyDictionary<string, string> IndexFields { get; init; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public IReadOnlyDictionary<string, string> IndexFieldSources { get; init; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public IReadOnlyList<string> Warnings { get; init; } = new List<string>();
        public string? ErrorCode { get; init; }
        public string? ErrorMessage { get; init; }

        public static RadicacionTrdHerenciaResult NotFound(long idExpediente, string sourceName, string warning)
        {
            return new RadicacionTrdHerenciaResult
            {
                Status = RadicacionCabinetIndexSourceStatus.NotFound,
                SourceName = sourceName,
                IdExpediente = idExpediente,
                Warnings = new[] { warning }
            };
        }
    }
}
