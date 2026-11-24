namespace MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;

/// <summary>Identidad extraída del principal autenticado, sin aceptar alias o usuarios del cuerpo HTTP.</summary>
public sealed record ActorActualizacionTipologia
{
    public int UsuarioGestionId { get; init; }
    public int UsuarioModuloId { get; init; }
    public string Contexto { get; init; } = string.Empty;
    public string AliasDocumental { get; init; } = string.Empty;
    public string? AliasWorkflow { get; init; }
}

/// <summary>Contexto canónico de escritura; no deriva autoridad del nombre de gabinete enviado por cliente.</summary>
public sealed record ContextoAutorizadoTipologia
{
    public string Contexto { get; init; } = string.Empty;
    public string Radicado { get; init; } = string.Empty;
    public string NombreGabinete { get; init; } = string.Empty;
    public long IdTramite { get; init; }
    public bool EsEntrante { get; init; }
    public long? IdTareaWorkflow { get; init; }
    public int? IdRutaWorkflow { get; init; }
    public long? IdEstadoWorkflow { get; init; }
}

/// <summary>Reúne autoridad del actor/contexto y existencia/vínculo documental, sin acreditar aún firmas ni expediente.</summary>
public sealed record DocumentoAutorizadoTipologia
{
    public ActorActualizacionTipologia Actor { get; init; } = new();
    public ContextoAutorizadoTipologia Contexto { get; init; } = new();
    public DocumentoInventarioTipologia Documento { get; init; } = new();
}

/// <summary>Relaciones del usuario de Gestión que deben coincidir con el claim del módulo.</summary>
public sealed class RelacionActorTipologiaRow
{
    public int IdGestion { get; init; }
    public int? IdWorkflow { get; init; }
    public int? IdRadicador { get; init; }
}

/// <summary>Cuenta Workflow y grupo/actividad/ruta existentes para la identidad de Gestión.</summary>
public sealed class IdentidadWorkflowTipologiaRow
{
    public int IdUsuario { get; init; }
    public int? IdGrupo { get; init; }
    public int? IdRuta { get; init; }
    public int? IdActividad { get; init; }
    public int? EstadoGrupo { get; init; }
    public int? EstadoRuta { get; init; }
    public string? NombreRuta { get; init; }
}

/// <summary>Estado activo de tarea; FechaSeleccion se conserva sin usarla para excluir tareas seleccionadas.</summary>
public sealed class TareaWorkflowTipologiaRow
{
    public long IdEstado { get; init; }
    public long IdTarea { get; init; }
    public int? IdRuta { get; init; }
    public int? IdActividad { get; init; }
    public int? IdUsuarioDirecto { get; init; }
    public int? IdUsuarioFlujo { get; init; }
    public int? Estado { get; init; }
    public int? EstadoActividadRadicacion { get; init; }
    public DateTime? FechaFin { get; init; }
    public DateTime? FechaSeleccion { get; init; }
    public string? TipoActividad { get; init; }
}

/// <summary>Datos adicionales de una tarea en la tabla de la ruta configurada.</summary>
public sealed class DatosTareaTipologiaRow
{
    public string? Radicado { get; init; }
    public long? IdGabinete { get; init; }
    public int? EstadoModuloRadicado { get; init; }
    public string? NombreTramite { get; init; }
}

/// <summary>Valor de configuración de campo de trámite de una ruta, nunca nombre libre del cliente.</summary>
public sealed class CampoTramiteTipologiaRow
{
    public string? Nombre { get; init; }
}

/// <summary>Trámite y dirección acreditados en el catálogo existente.</summary>
public sealed class TramiteContextoTipologiaRow
{
    public long IdTramite { get; init; }
    public int? Direccion { get; init; }
}

/// <summary>Candidato de Radicación con su actor, trámite, dirección y gabinete configurados.</summary>
public sealed class RadicacionContextoTipologiaRow
{
    public string? Radicado { get; init; }
    public int? IdUsuario { get; init; }
    public long? IdTramite { get; init; }
    public int? Direccion { get; init; }
    public string? NombreGabinete { get; init; }
}

/// <summary>Motor de las tablas cuyo bloqueo debe mantenerse durante la autorización de escritura.</summary>
public sealed class TablaContextoTipologiaRow
{
    public string? Nombre { get; init; }
    public string? Motor { get; init; }
}
