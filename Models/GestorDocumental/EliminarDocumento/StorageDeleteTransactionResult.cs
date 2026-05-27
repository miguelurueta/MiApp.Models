namespace MiApp.Models.Models.GestorDocumental.EliminarDocumento
{
    public sealed class StorageDeleteTransactionResult
    {
        public bool Success { get; init; }
        public string Code { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
        public StorageDeleteMutationReport? MutationReport { get; init; }
        public StorageDeletePhysicalResult? PhysicalResult { get; init; }

        public static StorageDeleteTransactionResult Ok(
            StorageDeleteMutationReport report,
            string code = "DELETE_DB_OK",
            string message = "Fase transaccional DB completada",
            StorageDeletePhysicalResult? physicalResult = null)
        {
            return new StorageDeleteTransactionResult
            {
                Success = true,
                Code = code,
                Message = message,
                MutationReport = report,
                PhysicalResult = physicalResult
            };
        }

        public static StorageDeleteTransactionResult Fail(
            string code,
            string message,
            StorageDeleteMutationReport? mutationReport = null,
            StorageDeletePhysicalResult? physicalResult = null)
        {
            return new StorageDeleteTransactionResult
            {
                Success = false,
                Code = code,
                Message = message,
                MutationReport = mutationReport,
                PhysicalResult = physicalResult
            };
        }
    }
}
