namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Enums
{
    public enum StoragePhase
    {
        RequestReceived = 1,
        Validation = 2,
        Transaction = 3,
        IdentityReservation = 4,
        GabineteInsert = 5,
        InventarioInsert = 6,
        ExpedienteIndex = 7,
        FileSystem = 8,
        Xml = 9,
        Compensation = 10,
        Completed = 11,
        Failed = 12
    }
}