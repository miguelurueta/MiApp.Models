namespace MiApp.Models.Models.Administracion.Seguridad.Rbac;

/// <summary>Estado interno leído bajo la unidad autorizada antes de decidir R10/R11; no es un DTO HTTP.</summary>
public sealed class RbacEstadoPermisoPerfil
{
    public RbacPerfilGestion? Perfil { get; init; }
    public RbacPermisoGestion? Permiso { get; init; }
    public RbacConcesionGestion? Relacion { get; init; }
    public bool PerfilDelActor { get; init; }
    public int UsuariosAfectados { get; init; }
}
