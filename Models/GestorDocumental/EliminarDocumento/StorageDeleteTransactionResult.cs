namespace MiApp.Models.Models.GestorDocumental.EliminarDocumento
{
    public sealed class StorageDeleteTransactionResult
    {
        public bool Success { get; init; }
        public string Code { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
        public StorageDeleteMutationReport? MutationReport { get; init; }

        public static StorageDeleteTransactionResult Ok(StorageDeleteMutationReport report)
        {
            return new StorageDeleteTransactionResult
            {
                Success = true,
                Code = "DELETE_DB_OK",
                Message = "Fase transaccional DB completada",
                MutationReport = report
            };
        }

        public static StorageDeleteTransactionResult Fail(string code, string message)
        {
            return new StorageDeleteTransactionResult
            {
                Success = false,
                Code = code,
                Message = message,
                MutationReport = null
            };
        }
    }
}
