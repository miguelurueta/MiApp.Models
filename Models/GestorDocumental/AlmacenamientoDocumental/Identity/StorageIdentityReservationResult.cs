namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Identity
{
    public sealed class StorageIdentityReservationResult
    {
        public required StorageIdentityModel Identity { get; init; }
        public long PreviousProxId { get; init; }
        public long NewProxId { get; init; }
        public int PreviousFolder { get; init; }
        public int NewFolder { get; init; }
        public int PreviousFolderPages { get; init; }
        public int NewFolderPages { get; init; }
        public long TamDisc { get; init; }
    }
}
