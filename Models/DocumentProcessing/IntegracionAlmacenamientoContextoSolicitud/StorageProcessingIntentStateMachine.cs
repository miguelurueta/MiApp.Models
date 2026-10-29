using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;

namespace MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;

public sealed record StorageProcessingTransitionContext(
    bool PhysicalConfirmed = false, bool ManifestStable = false, bool PolicyAllowsDispatch = false,
    bool HasJobs = false, bool AllFilesComplete = false, bool RetryableFailure = false,
    bool CancellationConfirmed = false, bool VersionReplaced = false, bool DuplicateReconciled = false,
    bool FailureDetected = false);

public static class StorageProcessingIntentStateMachine
{
    public static readonly IReadOnlySet<string> States = new HashSet<string>(StringComparer.Ordinal)
    { "waiting_physical_confirmation", "ready", "paused", "dispatched", "completed", "failed", "cancelled", "obsolete" };

    public static void Validate(string from, string to, StorageProcessingTransitionContext context)
    {
        var allowed = from switch
        {
            "waiting_physical_confirmation" => to is "ready" or "paused" or "failed" or "cancelled" or "obsolete",
            "ready" => to is "paused" or "dispatched" or "cancelled" or "obsolete" || to == "failed" && context.FailureDetected,
            "paused" => to is "ready" or "cancelled" or "obsolete" || to == "failed" && context.FailureDetected,
            "dispatched" => to is "completed" or "failed" or "obsolete" or "cancelled",
            "failed" => to is "ready" or "paused" or "cancelled" or "obsolete",
            "completed" => to == "obsolete",
            _ => false
        };
        if (!allowed || to == "ready" && (!context.PhysicalConfirmed || !context.ManifestStable || !context.PolicyAllowsDispatch)
            || to == "paused" && (!context.PhysicalConfirmed || !context.ManifestStable || context.PolicyAllowsDispatch)
            || to == "dispatched" && (!context.PhysicalConfirmed || !context.ManifestStable || !context.PolicyAllowsDispatch || !context.HasJobs)
            || to == "completed" && !context.AllFilesComplete
            || from == "failed" && to is "ready" or "paused" && !context.RetryableFailure
            || from == "dispatched" && to == "cancelled" && !context.CancellationConfirmed
            || to == "obsolete" && !context.VersionReplaced && !(from == "waiting_physical_confirmation" && context.DuplicateReconciled))
            throw new StorageProcessingException("STORAGE_PROCESSING_TRANSITION_INVALID");
    }
}
