namespace MiApp.Models.Models.Administracion.Seguridad.Rbac;

/// <summary>Estado completo relevante de una revisión; permanece interno y no depende de una página.</summary>
public sealed class RbacEstadoGestion
{
    public RbacPerfilGestion[] Perfiles { get; init; } = [];
    public RbacPersonaGestion[] Personas { get; init; } = [];
    public RbacMembresiaGestion[] Membresias { get; init; } = [];
    public RbacPermisoGestion[] Permisos { get; init; } = [];
    public RbacConcesionGestion[] Concesiones { get; init; } = [];
}
/// <summary>Proyección interna de metadatos y estado del perfil.</summary>
public sealed class RbacPerfilGestion
{
    public uint Id { get; set; }
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public bool Activo { get; set; }
    public DateTime CreadoEn { get; set; }
    public uint? CreadoPor { get; set; }
    public DateTime? ActualizadoEn { get; set; }
    public uint? ActualizadoPor { get; set; }
}
/// <summary>Estado de persona de Gestión; no contiene datos identificativos personales.</summary>
public sealed class RbacPersonaGestion
{
    public uint Id { get; set; }
    public bool Activo { get; set; }
}
/// <summary>Relación usuario-perfil con autoría, sin motivo privado.</summary>
public sealed class RbacMembresiaGestion
{
    public uint UsuarioId { get; set; }
    public uint PerfilId { get; set; }
    public bool Activo { get; set; }
    public DateTime AsignadoEn { get; set; }
    public uint? AsignadoPor { get; set; }
    public DateTime? RevocadoEn { get; set; }
    public uint? RevocadoPor { get; set; }
}
/// <summary>Catálogo relevante para identificar permisos efectivos y delegables.</summary>
public sealed class RbacPermisoGestion
{
    public uint Id { get; set; }
    public string Codigo { get; set; } = "";
    public bool Activo { get; set; }
}
/// <summary>Concesión permiso-perfil con estado y autoría.</summary>
public sealed class RbacConcesionGestion
{
    public uint PerfilId { get; set; }
    public uint PermisoId { get; set; }
    public bool Activo { get; set; }
    public DateTime AsignadoEn { get; set; }
    public uint? AsignadoPor { get; set; }
}
/// <summary>Resultado de revisión sin snapshot ni información personal pública.</summary>
public sealed class RbacImpactoGestion
{
    public string Operacion { get; init; } = "";
    public string EstadoAnterior { get; init; } = "";
    public string EstadoActual { get; init; } = "";
    public string HuellaImpacto { get; init; } = "";
    public int UsuariosAfectados { get; init; }
    public bool RequiereNuevoLogin { get; init; }
}

/// <summary>Lectura interna indivisible para detalle e impacto; el snapshot nunca se publica en HTTP.</summary>
public sealed class RbacRevisionGestion
{
    public required RbacEstadoGestion Estado { get; init; }
    public required RbacImpactoGestion Impacto { get; init; }
}
