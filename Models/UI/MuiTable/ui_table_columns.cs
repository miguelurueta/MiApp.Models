using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.UI.MuiTable
{
    /// <summary>
    /// Configuracion de columnas para tablas UI dinamicas.
    /// </summary>
    [Table("ui_table_columns")]
    public sealed class ui_table_columns
    {
        [Key]
        [Column("id")]
        public int id { get; set; }

        [Column("table_id")]
        public string table_id { get; set; } = string.Empty;

        [Column("column_name")]
        public string column_name { get; set; } = string.Empty;

        [Column("ui_key")]
        public string ui_key { get; set; } = string.Empty;

        [Column("header_alias")]
        public string header_alias { get; set; } = string.Empty;

        [Column("data_type")]
        public string data_type { get; set; } = "text";

        [Column("render_type")]
        public string render_type { get; set; } = "grid_text";

        [Column("visible")]
        public int visible { get; set; }

        [Column("sortable")]
        public int sortable { get; set; }

        [Column("display_order")]
        public int display_order { get; set; }

        [Column("width")]
        public int width { get; set; }

        [Column("align")]
        public string align { get; set; } = "left";

        [Column("is_action_column")]
        public int is_action_column { get; set; }
    }
}
