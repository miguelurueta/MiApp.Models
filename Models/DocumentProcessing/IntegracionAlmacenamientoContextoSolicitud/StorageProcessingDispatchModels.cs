namespace MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;

public sealed record StorageProcessingRetry(string State, int? DelaySeconds = null);

public sealed class StorageProcessingDispatchOptions
{
    public bool Enabled { get; set; }
    public int BatchSize { get; set; } = 10;
    public int LeaseSeconds { get; set; } = 120;
    public int MaxConcurrentDocuments { get; set; } = 1;
    public int MaxTransientAttempts { get; set; } = 5;
    public int MaxBackoffSeconds { get; set; } = 300;
}

public sealed class StorageProcessingDispatchAttempt
{
    public long Id { get; set; }
    public long IntentId { get; set; }
    public int AttemptNumber { get; set; }
    public string ScopeKey { get; set; } = "";
    public string ProfileKey { get; set; } = "";
    public string Owner { get; set; } = "";
    public long ClaimRevision { get; set; }
    public DateTime LeaseUntil { get; set; }
    public string Status { get; set; } = "running";
    public string EffectivePolicySnapshot { get; set; } = "";
    public string RequestId { get; set; } = "";
    public string? LastErrorCode { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
}

public sealed class StorageProcessingDispatch
{
    public long Id { get; set; }
    public long IntentId { get; set; }
    public long ManifestFileId { get; set; }
    public string DispatchKey { get; set; } = "";
    public string CanonicalIdentity { get; set; } = "";
    public string ProcessorType { get; set; } = "";
    public long? DocprocJobId { get; set; }
    public long? OcrJobId { get; set; }
    public long? OfficeJobId { get; set; }
    public string Status { get; set; } = "reserved";
    public long Revision { get; set; } = 1;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public sealed class StorageProcessingBackfill
{
    public long Id { get; set; }
    public string OperationKey { get; set; } = "";
    public string CanonicalRequest { get; set; } = "";
    public string ScopeKey { get; set; } = "";
    public string Cabinet { get; set; } = "";
    public string Status { get; set; } = "accepted";
    public int CheckpointVersion { get; set; } = 1;
    public long LastDocumentId { get; set; }
    public long UpperDocumentId { get; set; }
    public int BatchSize { get; set; }
    public long ProcessedCount { get; set; }
    public long SkippedCount { get; set; }
    public long FailedCount { get; set; }
    public long Revision { get; set; } = 1;
    public int Attempts { get; set; }
    public string? LeaseOwner { get; set; }
    public DateTime? LeaseUntil { get; set; }
    public DateTime? NextAttemptAt { get; set; }
    public string? LastErrorCode { get; set; }
    public int ActorId { get; set; }
    public string RequestId { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
}

public sealed record StorageProcessingClaim(StorageProcessingIdentity Identity, StorageProcessingIntent Intent,
    StorageProcessingEffectivePolicy Policy, string Owner, long Revision, long AttemptId, int MaxConcurrentDocuments, bool CanCreateJobs = true);

public sealed record StorageProcessingBackfillItem(long DocumentId, StorageProcessingAdmission? Admission, bool Skip = false, string? ErrorCode = null);

public static class StorageProcessingDispatchIdentity
{
    public static StorageProcessingCanonicalKey ForFile(StorageProcessingIntent intent, StorageProcessingManifestFile file)
    {
        if (intent.ManifestId != file.ManifestId || string.IsNullOrWhiteSpace(intent.CanonicalIdentity)
            || file.Id <= 0 || file.Ordinal < 0)
            throw new StorageProcessingException("STORAGE_PROCESSING_FILE_IDENTITY_INVALID");
        return StorageProcessingCanonicalIdentity.Encode("storage-dispatch-v1", intent.CanonicalIdentity,
            StorageProcessingCanonicalIdentity.Number(file.Ordinal), file.LogicalFileId,
            StorageProcessingCanonicalIdentity.Hash(file.FileHash), StorageProcessingCanonicalIdentity.Number(file.SizeBytes));
    }
}
