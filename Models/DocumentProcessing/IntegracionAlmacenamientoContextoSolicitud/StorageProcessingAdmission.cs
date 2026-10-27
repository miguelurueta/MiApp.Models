namespace MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;

// Stored in policy_snapshot as a versioned envelope. It contains no absolute roots or credentials.
public sealed record StorageProcessingAdmissionSnapshot(
    int Version, StorageProcessingEffectivePolicy Policy, string RelativeDirectory,
    string RequiredXml, IReadOnlyList<StorageProcessingFile> Files);

public sealed record StorageProcessingRecoveryPage(int Confirmed, long NextCursor);

public sealed class StorageProcessingAdmission
{
    public required StorageProcessingIdentity Identity { get; init; }
    public required StorageProcessingAdmissionSnapshot Snapshot { get; init; }
    public required string StorageOperationId { get; init; }
    public long IntentId { get; set; }
}
