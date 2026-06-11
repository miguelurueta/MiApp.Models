namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders
{
    public enum CabinetIndexFieldOwnershipStrategy
    {
        FrontendOwned,
        ProviderOwned,
        ProviderOwnedWhenSourceExists,
        FailOnConflict,
        WarnAndKeepRequest,
        WarnAndKeepProvider
    }
}
