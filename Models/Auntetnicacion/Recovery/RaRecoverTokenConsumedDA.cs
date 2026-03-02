using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MiApp.Models.Models.Auntetnicacion.Recovery
{
    [Table("ra_recover_token_consumed")]
    public class RaRecoverTokenConsumedDA
    {
        [Column("jti")]
        public string jti { get; set; } = default!;

        [Column("consumed_at_utc")]
        public DateTime consumed_at_utc { get; set; }
    }
}
