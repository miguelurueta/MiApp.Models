using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.Models.Models.Auntetnicacion
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string TokenHash { get; set; } = "";
        public DateTime Expira { get; set; }
        public DateTime Creado { get; set; }
        public DateTime? Revocado { get; set; }
        public string? ReemplazadoPor { get; set; }
    }
}
