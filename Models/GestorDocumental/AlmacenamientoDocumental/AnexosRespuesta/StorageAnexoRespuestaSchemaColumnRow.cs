namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta
{
    public sealed class StorageAnexoRespuestaSchemaColumnRow
    {
        public string ColumnName { get; init; } = string.Empty;
        public string DataType { get; init; } = string.Empty;
        public string IsNullable { get; init; } = string.Empty;
        public long? CharacterMaximumLength { get; init; }
        public string ColumnKey { get; init; } = string.Empty;
    }
}
