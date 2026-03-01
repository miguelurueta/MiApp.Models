using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.Models.Models.Auntetnicacion
{
    public enum SecondFactorProviderType
    {
        EMAIL = 1,
        TOTP = 2
    }
    public class SegundoFactorResultado

    {
        public bool RequiereSegundoFactor { get; set; }
        public string ChallengeId { get; set; } = default!;
        public SecondFactorProviderType Proveedor { get; set; }
        public string? DestinoEnmascarado { get; set; }
        public int TiempoExpira { get; set; }
        }
}
