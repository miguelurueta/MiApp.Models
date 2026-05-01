using System;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Exceptions
{
    public sealed class StoragePhysicalException : StorageException
    {
        public StoragePhysicalException(string message) : base(message)
        {
        }

        public StoragePhysicalException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}