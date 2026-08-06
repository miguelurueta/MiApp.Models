namespace MiApp.Models.Models.Administracion.Seguridad.Rbac;

public sealed class AdmPerfil
{
    public uint IdPerfil { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

public sealed class AdmPermiso
{
    public uint IdPermiso { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Modulo { get; set; } = string.Empty;
    public bool Activo { get; set; }
}
