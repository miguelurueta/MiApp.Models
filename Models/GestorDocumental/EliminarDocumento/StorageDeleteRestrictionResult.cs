using System;
using System.Collections.Generic;
using System.Linq;

namespace MiApp.Models.Models.GestorDocumental.EliminarDocumento
{
    public sealed class StorageDeleteRestrictionResult
    {
        public bool CanDelete { get; init; }
        public IReadOnlyList<StorageDeleteRestrictionError> Errors { get; init; } =
            Array.Empty<StorageDeleteRestrictionError>();

        public static StorageDeleteRestrictionResult Allow()
        {
            return new StorageDeleteRestrictionResult
            {
                CanDelete = true,
                Errors = Array.Empty<StorageDeleteRestrictionError>()
            };
        }

        public static StorageDeleteRestrictionResult Block(IEnumerable<StorageDeleteRestrictionError> errors)
        {
            var materialized = (errors ?? Enumerable.Empty<StorageDeleteRestrictionError>())
                .Where(e => e != null)
                .ToArray();

            return new StorageDeleteRestrictionResult
            {
                CanDelete = false,
                Errors = materialized
            };
        }
    }
}
