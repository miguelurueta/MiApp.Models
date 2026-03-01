using MiApp.DTOs.DTOs.Autenticacion;
using MiApp.Models.Account;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiApp.Models.Models.Auntetnicacion
{
    public class UserAuthContext
    {
        public string AuthUserId { get; set; } = default!; // EMPRESA:MODULO:USERID
        public int IdEmpresa { get; set; }
        public int IdModulo { get; set; }
        // 👇 ESTA ES LA PIEZA QUE FALTABA
        public GestorModulo Modulo { get; set; } = default!;
        public UsuarioAutenticadoDTO Usuario { get; set; } = default!;
        public string Purpose { get; set; } = "";
    }
}
