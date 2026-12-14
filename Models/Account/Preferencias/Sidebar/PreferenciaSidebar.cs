namespace MiApp.Models.Models.Account.Preferencias.Sidebar;

/// <summary>Fila persistida; sus fechas DATETIME se interpretan exclusivamente como UTC.</summary>
public sealed class PreferenciaSidebar
{
    public uint UsuarioGestionId { get; set; }
    public string SidebarColor { get; set; } = string.Empty;
    public string SidebarPattern { get; set; } = string.Empty;
    public int Revision { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

/// <summary>Resultado funcional de una transacción confirmada o rechazada sin cambio.</summary>
public enum EstadoGuardadoSidebar
{
    Guardado,
    RevisionEnConflicto,
    LimiteDeRevision,
    PropietarioNoVigente
}

/// <summary>Separa el estado de persistencia del contrato HTTP público.</summary>
public sealed class ResultadoGuardadoSidebar
{
    public EstadoGuardadoSidebar Estado { get; init; }
    public PreferenciaSidebar? Preferencia { get; init; }
}
