using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.GestorDocumental.Editor
{
    [Table("ra_editor_document_context")]
    public sealed class RaEditorDocumentContext
    {
        [Key]
        [Column("context_id")]
        public long ContextId { get; set; }

        [Column("document_id")]
        public long DocumentId { get; set; }

        [Column("context_definition_id")]
        public long ContextDefinitionId { get; set; }

        [Column("entity_id")]
        public long EntityId { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; }

        [Column("created_by")]
        public string? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("deactivated_by")]
        public string? DeactivatedBy { get; set; }

        [Column("deactivated_at")]
        public DateTime? DeactivatedAt { get; set; }
    }
}
