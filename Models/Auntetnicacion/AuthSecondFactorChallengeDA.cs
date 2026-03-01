using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Auntetnicacion
{
    [Table("ra_auth_second_factor_challenge")]
    public class AuthSecondFactorChallengeDA
    {

        public long Id { get; set; }
        [Key]
        public Guid ChallengeId { get; set; }

        [Required]
        public string AuthUserId { get; set; } = default!;

        [Required]
        public string Provider { get; set; } = default!; // EMAIL | TOTP

        public string? CodeHash { get; set; }

        [Required]
        public DateTime ExpiresAtUtc { get; set; }

        [Required]
        public bool Consumed { get; set; }

        [Required]
        public int Attempts { get; set; }

        [Required]
        public DateTime CreatedAtUtc { get; set; }
        [Required]
        public string? AuthPayloadJson { get; set; }
    }
}
