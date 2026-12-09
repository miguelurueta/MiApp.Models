namespace MiApp.Models.Models.Administracion.Seguridad.Rbac;

/// <summary>Identifica exclusivamente las consultas administrativas de SCRUM-504.</summary>
public enum RbacConsultaTipo { Perfiles, Perfil, Permisos, PerfilPermisos, PerfilUsuarios, UsuarioPerfiles, UsuarioEfectivos, Auditoria, PerfilCatalogoPermisos, Usuarios }

/// <summary>Criterios internos validados por el servicio; no contiene SQL ni alias recibido del cliente.</summary>
public sealed class RbacConsultaCriterios
{
    public RbacConsultaTipo Tipo { get; init; }
    public string? PerfilCodigo { get; init; }
    public uint UsuarioId { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }
    public string? Buscar { get; init; }
    public bool? Activo { get; init; }
    public bool? RelacionActiva { get; init; }
    public string? EstadoAsignacion { get; init; }
    public string? Modulo { get; init; }
    public string? Origen { get; init; }
    public string? Familia { get; init; }
    public uint? ActorId { get; init; }
    public uint? DestinatarioId { get; init; }
    public DateTime? DesdeUtc { get; init; }
    public DateTime? HastaUtc { get; init; }
}

/// <summary>Proyección de persistencia interna; el servicio selecciona el contrato público específico de cada ruta.</summary>
public sealed class RbacConsultaFila
{
    public uint Id { get; set; }
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public string Modulo { get; set; } = "";
    public bool Activo { get; set; }
    /// <summary>Total de vínculos permiso-perfil, incluso inactivos.</summary>
    public long PermisosVinculados { get; set; }
    /// <summary>Vínculos activos con permiso activo; configuración, independiente del estado del perfil.</summary>
    public long PermisosActivos { get; set; }
    /// <summary>Total de membresías del perfil, incluso revocadas.</summary>
    public long UsuariosVinculados { get; set; }
    /// <summary>Membresías activas de personas activas; independiente del estado del perfil.</summary>
    public long UsuariosActivos { get; set; }
    public DateTime CreadoEn { get; set; }
    public uint? CreadoPor { get; set; }
    public DateTime? ActualizadoEn { get; set; }
    public uint? ActualizadoPor { get; set; }
    public string PerfilCodigo { get; set; } = "";
    public bool PerfilActivo { get; set; }
    public bool RelacionActiva { get; set; }
    public DateTime AsignadoEn { get; set; }
    public uint? AsignadoPor { get; set; }
    public DateTime? RevocadoEn { get; set; }
    public uint? RevocadoPor { get; set; }
    public uint UsuarioId { get; set; }
    public string Login { get; set; } = "";
    public long OtrosPerfilesActivos { get; set; }
    public string EstadoAsignacion { get; set; } = "ausente";
    public bool? RelacionContextualActiva { get; set; }
    public DateTime? AsignacionContextualEn { get; set; }
    public IReadOnlyList<RbacPerfilOrigenModelo> PerfilesOrigenDetalle { get; set; } = Array.Empty<RbacPerfilOrigenModelo>();
    public bool UsuarioActivo { get; set; }
    public string Origen { get; set; } = "";
    public ulong EventoId { get; set; }
    public string Familia { get; set; } = "";
    public string Operacion { get; set; } = "";
    public string? PermisoCodigo { get; set; }
    public uint? DestinatarioId { get; set; }
    public uint ActorId { get; set; }
    public string EstadoAnterior { get; set; } = "";
    public string EstadoActual { get; set; } = "";
    public bool CambioAplicado { get; set; }
    public DateTime FechaUtc { get; set; }
    public string CorrelacionEvento { get; set; } = "";
    public IReadOnlyList<string> PerfilesOrigen { get; set; } = Array.Empty<string>();
}

/// <summary>Página interna con total calculado bajo el mismo snapshot de las filas.</summary>
/// <param name="Filas">Filas del filtro acotadas a la página.</param>
/// <param name="Total">Total global del filtro, no filas de la página.</param>
public sealed record RbacConsultaPagina(RbacConsultaFila[] Filas, int Total);

/// <summary>Origen interno con código y nombre del perfil activo que concede el permiso.</summary>
public sealed class RbacPerfilOrigenModelo
{
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
}
