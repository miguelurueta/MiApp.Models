namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Options
{
    public sealed class StorageFolderPolicyOptions
    {
        public const int LegacyMaxPaginasPorCarpeta = 230;
        public const int DefaultMaxNumeroCarpeta = 99999;
        public const int DefaultWarnNumeroCarpetaDesde = 90000;

        public int MaxPaginasPorCarpeta { get; init; } = LegacyMaxPaginasPorCarpeta;
        public int MaxNumeroCarpeta { get; init; } = DefaultMaxNumeroCarpeta;
        public int WarnNumeroCarpetaDesde { get; init; } = DefaultWarnNumeroCarpetaDesde;

        public void Validate()
        {
            if (MaxPaginasPorCarpeta < LegacyMaxPaginasPorCarpeta)
            {
                throw new InvalidOperationException("StorageEngine:FolderPolicy:MaxPaginasPorCarpeta debe ser mayor o igual a 230");
            }

            if (MaxNumeroCarpeta <= 0)
            {
                throw new InvalidOperationException("StorageEngine:FolderPolicy:MaxNumeroCarpeta debe ser mayor que cero");
            }

            if (WarnNumeroCarpetaDesde <= 0)
            {
                throw new InvalidOperationException("StorageEngine:FolderPolicy:WarnNumeroCarpetaDesde debe ser mayor que cero");
            }

            if (WarnNumeroCarpetaDesde >= MaxNumeroCarpeta)
            {
                throw new InvalidOperationException("StorageEngine:FolderPolicy:WarnNumeroCarpetaDesde debe ser menor que MaxNumeroCarpeta");
            }
        }
    }
}
