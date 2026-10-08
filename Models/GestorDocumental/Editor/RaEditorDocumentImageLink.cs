using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.GestorDocumental.Editor
{
    [Table("ra_editor_document_image_links")]
    public class RaEditorDocumentImageLink
    {
        [Key]
        [Column("link_id")]
        public long LinkId { get; set; }

        [Column("document_id")]
        public long DocumentId { get; set; }

        [Column("image_id")]
        public long ImageId { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }
    }
}
