namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class GabineteFieldMetadata
    {
        public string FieldName { get; init; } = string.Empty;
        public bool IsRequired { get; init; }
        public int Orden { get; init; }
    }
}