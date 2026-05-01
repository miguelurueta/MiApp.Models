using System;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Exceptions
{
    public sealed class StorageTransactionException : StorageException
    {
        public StorageTransactionException(string message) : base(message)
        {
        }

        public StorageTransactionException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}