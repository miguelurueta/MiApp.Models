using System.Security.Cryptography;
using System.Text;

namespace MiApp.Models.Models.GestionCorrespondencia.AgentContext.Comun;

public sealed class AgentContextEvidence
{
    public long id { get; set; }
    public string scope_key { get; set; } = "";
    public string context_call_id { get; set; } = "";
    public string schema_version { get; set; } = "agent-context-v1";
    public string request_id { get; set; } = "";
    public int? actor_id { get; set; }
    public string reference_set_json { get; set; } = "[]";
    public string payload_digest { get; set; } = "";
    public bool truncated { get; set; }
    public DateTime created_at { get; set; }
    public DateTime expires_at { get; set; }
}
public sealed class AgentContextEvidenceSource
{
    public long DocumentContextId { get; set; }
    public string SourceType { get; set; } = "historico";
    public string StableSourceId { get; set; } = "";
    public string SourceVersion { get; set; } = "";
    public string ExtractionRef { get; set; } = "";
    public string FragmentId { get; set; } = "";
    public string TextDigest { get; set; } = "";
}
public sealed record AgentContextResolvedSource(string Status, string? Text = null, bool Truncated = false);
public static class AgentContextDigest
{
    public static string Of(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();
}
