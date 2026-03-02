using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MiApp.Models.Models.Auntetnicacion.Recovery
{
    [Table("ra_recover_rate_limit")]
    public class RaRecoverRateLimitDA
    {
        [Column("rate_key")]
        public string rate_key { get; set; } = default!;

        [Column("attempts")]
        public int attempts { get; set; }

        [Column("window_start_utc")]
        public DateTime window_start_utc { get; set; }
    }
}
