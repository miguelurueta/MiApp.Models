namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Gabinete
{
    public sealed class GabineteFieldMetadata
    {
        public string FieldName { get; init; } = string.Empty;
        public bool IsRequired { get; init; }
        public int Orden { get; init; }
        public string DeclaredType { get; init; } = string.Empty;
        public string NormalizedType { get; init; } = string.Empty;
        public int? MaxLength { get; init; }
        public bool IsUiEnabled { get; init; } = true;
        public bool IsPhysicalColumnPresent { get; init; } = true;
        public string? PhysicalDataType { get; init; }
        public int? PhysicalMaxLength { get; init; }
    }
}
