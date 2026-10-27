using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;

namespace MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;

public static class StorageProcessingManifestVersion
{
    public static StorageProcessingManifestDescriptor Compute(IEnumerable<StorageProcessingFile> input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var files = input.Select(f => f with {
            LogicalFileId = StorageProcessingCanonicalIdentity.Required(f.LogicalFileId, 200),
            FileHash = StorageProcessingCanonicalIdentity.Hash(f.FileHash)
        }).OrderBy(f => f.Ordinal).ThenBy(f => f.LogicalFileId, StringComparer.Ordinal).ToArray();
        if (files.Length == 0 || files.Any(f => f.Ordinal < 0)
            || files.Select(f => f.Ordinal).Distinct().Count() != files.Length
            || files.Select(f => f.LogicalFileId).Distinct(StringComparer.Ordinal).Count() != files.Length)
            throw new StorageProcessingException("STORAGE_PROCESSING_MANIFEST_INVALID");
        var fields = new List<string?> { StorageProcessingCanonicalIdentity.Number(files.Length) };
        foreach (var f in files)
            fields.AddRange([StorageProcessingCanonicalIdentity.Number(f.Ordinal), f.LogicalFileId, f.FileHash, StorageProcessingCanonicalIdentity.Number(f.SizeBytes)]);
        return new(StorageProcessingCanonicalIdentity.Encode("storage-manifest-v1", fields.ToArray()), Array.AsReadOnly(files));
    }
}
