using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.Models.Models.Auntetnicacion
{
    public class SecondFactorChallenge
    {
        public long Id { get; set; }
        public Guid ChallengeId { get; set; }
        public string AuthUserId { get; set; } = default!;
        public string Provider { get; set; } = default!;
        public string? CodeHash { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
        public bool Consumed { get; set; }
        public int Attempts { get; set; }
    }

}
