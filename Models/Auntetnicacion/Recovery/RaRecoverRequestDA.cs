using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MiApp.Models.Models.Auntetnicacion.Recovery
{
    [Table("ra_recover_request")]
    public class RaRecoverRequestDA
    {
        [Column("id_recover_request")]
        public long id_recover_request { get; set; }

        [Column("id_empresa")]
        public int id_empresa { get; set; }

        [Column("id_modulo")]
        public int id_modulo { get; set; }

        [Column("login")]
        public string login { get; set; } = default!;

        [Column("request_ip")]
        public string request_ip { get; set; } = default!;

        [Column("user_agent")]
        public string? user_agent { get; set; }

        [Column("status")]
        public string status { get; set; } = default!;

        [Column("created_at_utc")]
        public DateTime created_at_utc { get; set; }

        [Column("updated_at_utc")]
        public DateTime? updated_at_utc { get; set; }
    }
}
