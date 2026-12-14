namespace MiApp.Models.Models.Account.Preferencias.Sidebar;

/// <summary>Origen autorizado del usuario; no representa un selector aceptado desde el cliente.</summary>
public enum OrigenUsuarioSidebar { Gestion, Workflow, DocuArchi, Radicacion }

/// <summary>Proyección mínima del catálogo servidor, sin credenciales de conexión.</summary>
public sealed class ModuloSidebar
{
    public int ModuloId { get; set; }
    public int EmpresaId { get; set; }
    public string TipoModulo { get; set; } = string.Empty;
    public string Alias { get; set; } = string.Empty;
    public int EstadoModulo { get; set; }
    public int EstadoEmpresa { get; set; }
}

/// <summary>Vínculo directo y vigencia acreditados por la fuente correspondiente.</summary>
public sealed class IdentidadSidebar
{
    public uint UsuarioGestionId { get; set; }
    public int? EmpresaId { get; set; }
    public bool AccesoVigente { get; set; }
}
