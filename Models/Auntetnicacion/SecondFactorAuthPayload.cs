using MiApp.DTOs.DTOs.Autenticacion;
using MiApp.Models.Account;

namespace MiApp.Models.Models.Auntetnicacion
{
    public class SecondFactorAuthPayload
    {
        public int IdEmpresa { get; set; }
        public GestorModulo Modulo { get; set; } = default!;
        public UsuarioAutenticadoDTO Usuario { get; set; } = default!;
    }
}
