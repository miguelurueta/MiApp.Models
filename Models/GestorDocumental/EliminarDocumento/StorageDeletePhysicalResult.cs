using System;
using System.Collections.Generic;

namespace MiApp.Models.Models.GestorDocumental.EliminarDocumento
{
    public sealed class StorageDeletePhysicalResult
    {
        public bool Success { get; init; }
        public string Code { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
        public long IdAlmacen { get; init; }
        public string RequestId { get; init; } = string.Empty;
        public IReadOnlyList<string> DeletedFiles { get; init; } = Array.Empty<string>();
        public IReadOnlyList<string> MissingFiles { get; init; } = Array.Empty<string>();
        public IReadOnlyList<string> FailedFiles { get; init; } = Array.Empty<string>();
        public bool CompensationExecuted { get; init; }
        public bool XmlIndexReconciliationMarked { get; init; }

        public static StorageDeletePhysicalResult Ok(
            long idAlmacen,
            string requestId,
            IReadOnlyList<string>? deletedFiles = null,
            IReadOnlyList<string>? missingFiles = null)
        {
            var missing = missingFiles ?? Array.Empty<string>();
            var code = missing.Count > 0 ? "DELETE_PHYSICAL_OK_MISSING" : "DELETE_PHYSICAL_OK";
            var message = missing.Count > 0
                ? "Fase física completada con artefactos ausentes tolerados"
                : "Fase física completada";

            return new StorageDeletePhysicalResult
            {
                Success = true,
                Code = code,
                Message = message,
                IdAlmacen = idAlmacen,
                RequestId = requestId,
                DeletedFiles = deletedFiles ?? Array.Empty<string>(),
                MissingFiles = missing,
                FailedFiles = Array.Empty<string>(),
                CompensationExecuted = false,
                XmlIndexReconciliationMarked = false
            };
        }

        public static StorageDeletePhysicalResult Fail(
            string code,
            string message,
            long idAlmacen,
            string requestId,
            IReadOnlyList<string>? deletedFiles = null,
            IReadOnlyList<string>? missingFiles = null,
            IReadOnlyList<string>? failedFiles = null,
            bool compensationExecuted = false)
        {
            return new StorageDeletePhysicalResult
            {
                Success = false,
                Code = code,
                Message = message,
                IdAlmacen = idAlmacen,
                RequestId = requestId,
                DeletedFiles = deletedFiles ?? Array.Empty<string>(),
                MissingFiles = missingFiles ?? Array.Empty<string>(),
                FailedFiles = failedFiles ?? Array.Empty<string>(),
                CompensationExecuted = compensationExecuted,
                XmlIndexReconciliationMarked = false
            };
        }
    }
}
