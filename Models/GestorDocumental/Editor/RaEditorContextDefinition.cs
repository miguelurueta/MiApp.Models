using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.GestorDocumental.Editor
{
    [Table("ra_editor_context_definitions")]
    public sealed class RaEditorContextDefinition
    {
        [Key]
        [Column("context_definition_id")]
        public long ContextDefinitionId { get; set; }

        [Required]
        [Column("context_code")]
        public string ContextCode { get; set; } = null!;

        [Required]
        [Column("entity_name")]
        public string EntityName { get; set; } = null!;

        [Required]
        [Column("relation_type")]
        public string RelationType { get; set; } = null!;

        [Column("module_name")]
        public string? ModuleName { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; }

        [Column("allow_multiple_documents")]
        public bool AllowMultipleDocuments { get; set; }

        [Column("allow_multiple_contexts_per_document")]
        public bool AllowMultipleContextsPerDocument { get; set; }

        [Column("requires_unique_entity")]
        public bool RequiresUniqueEntity { get; set; }

        [Column("created_by")]
        public string? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }
    }
}
