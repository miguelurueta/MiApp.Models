using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core;
using System.Collections.Generic;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Exceptions
{
    public sealed class StorageValidationException : StorageException
    {
        public IReadOnlyList<StorageError> Errors { get; }

        public StorageValidationException(IReadOnlyList<StorageError> errors)
            : base("Storage validation failed.")
        {
            Errors = errors;
        }
    }
}