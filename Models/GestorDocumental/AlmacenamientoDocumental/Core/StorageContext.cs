using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Validation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Options;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Gabinete;
using System;
using System.Collections.Generic;
using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core
{
    public sealed class StorageContext
    {
        public required string DefaultDbAlias { get; init; }
        public required string Usuario { get; init; }
        public required int UsuarioId { get; init; }
        public required string RequestId { get; init; }
        public required string NombreGabinete { get; init; }
        public required string RutaTemporalId { get; init; }
        public required string NombreDocumento { get; init; }
        public required IReadOnlyList<string> ArchivosTemporales { get; init; }
        public string? IpTrans { get; set; }
        public AlmacenarDocumentoCommand? Command { get; set; }
        public CabinetIndexSeedEnvelope? CabinetIndexSeed { get; set; }
        public StorageCabinetIndexSeedModel? StorageCabinetIndexSeed { get; set; }
        public CabinetIndexProviderExecutionContext? CabinetIndexProviderContext { get; set; }
        public StorageCabinetIndexResolution? CabinetIndexResolution { get; set; }
        public IReadOnlyList<string> PreindexValues { get; set; } = Array.Empty<string>();
        public IReadOnlyList<CampoIndexacionDto> EffectiveCamposIndexacion { get; set; } = Array.Empty<CampoIndexacionDto>();
        public IReadOnlyList<StorageIndexFieldInputModel> StorageEffectiveCamposIndexacion { get; set; } = Array.Empty<StorageIndexFieldInputModel>();
        public IReadOnlyList<GabineteFieldMetadata> GabineteFieldsMetadata { get; set; } = Array.Empty<GabineteFieldMetadata>();
        public StorageResolvedOptionsModel? ResolvedOptions { get; set; }
        public StorageDocumentPhysicalMetadata? PhysicalMetadata { get; set; }
        public StorageExtensionClassificationModel? ExtensionClassification { get; set; }
        public StorageResolvedDescriptorsModel? ResolvedDescriptors { get; set; }
        public ExpedienteUnidadLegacyResult? ExpedienteUnidadResult { get; set; }
    }
}
