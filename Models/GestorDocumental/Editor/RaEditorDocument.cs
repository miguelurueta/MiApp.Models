using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.GestorDocumental.Editor
{
    [Table("ra_editor_documents")]
    public class RaEditorDocument
    {
        [Key]
        [Column("document_id")]
        [System.Text.Json.Serialization.JsonPropertyName("documentId")]
        public long DocumentId { get; set; }

        [Column("template_id")]
        [System.Text.Json.Serialization.JsonPropertyName("templateId")]
        public long? TemplateId { get; set; }

        [Column("template_version")]
        [System.Text.Json.Serialization.JsonPropertyName("templateVersion")]
        public int? TemplateVersion { get; set; }

        [Column("document_title")]
        [System.Text.Json.Serialization.JsonPropertyName("documentTitle")]
        public string? DocumentTitle { get; set; }

        [Required]
        [Column("format_code")]
        [System.Text.Json.Serialization.JsonPropertyName("formatCode")]
        public string FormatCode { get; set; } = null!;

        [Required]
        [Column("document_html")]
        [System.Text.Json.Serialization.JsonPropertyName("documentHtml")]
        public string DocumentHtml { get; set; } = null!;

        [Required]
        [Column("status_code")]
        [System.Text.Json.Serialization.JsonPropertyName("statusCode")]
        public string StatusCode { get; set; } = null!;

        [Column("created_by")]
        [System.Text.Json.Serialization.JsonPropertyName("createdBy")]
        public string? CreatedBy { get; set; }

        [Column("updated_by")]
        [System.Text.Json.Serialization.JsonPropertyName("updatedBy")]
        public string? UpdatedBy { get; set; }

        [Column("created_at")]
        [System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public DateTime? CreatedAt { get; set; }

        [Column("updated_at")]
        [System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        public DateTime? UpdatedAt { get; set; }
    }
}
