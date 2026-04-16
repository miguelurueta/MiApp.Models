using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.GestorDocumental.Editor
{
    [Table("ra_editor_document_image_links")]
    public class RaEditorDocumentImageLink
    {
        [Key]
        [Column("LinkId")]
        public long LinkId { get; set; }

        [Column("DocumentId")]
        public long DocumentId { get; set; }

        [Column("ImageId")]
        public long ImageId { get; set; }

        [Column("CreatedAt")]
        public DateTime? CreatedAt { get; set; }
    }
}
