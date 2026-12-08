namespace MiApp.Models.Models.Administracion.Seguridad.Rbac;

/// <summary>Identidad de Gestión y base aislada acreditadas por el servidor; nunca se enlaza desde un request.</summary>
/// <param name="ActorId">Identidad positiva de remit_dest_interno.</param>
/// <param name="EmpresaId">Empresa autenticada asociada al ámbito.</param>
/// <param name="ModuloId">Módulo de Gestión autenticado.</param>
/// <param name="Alias">Alias canónico de configuración acreditada.</param>
public sealed record RbacAdministracionContexto(uint ActorId, int EmpresaId, int ModuloId, string Alias);

/// <summary>Configuración explícita de un ámbito de Gestión; ausencia de acreditación deshabilita la administración.</summary>
public sealed class RbacAmbitoConfigurado
{
    public string Alias { get; set; } = "";
    public int EmpresaId { get; set; }
    public int ModuloId { get; set; }
    public string ModuloNombre { get; set; } = "";
    public bool AislamientoVerificado { get; set; }
}

/// <summary>Catálogo explícito; no acredita aislamiento por la sola existencia de una conexión.</summary>
public sealed class RbacAdministracionOpciones
{
    public List<RbacAmbitoConfigurado> Ambitos { get; set; } = [];
}

/// <summary>Fallo funcional controlado; la causa interna no pertenece al contrato serializado.</summary>
public sealed class RbacAdministracionException : Exception
{
    public string Codigo { get; }
    public string Etapa { get; }
    public string Operacion { get; }

    /// <summary>Conserva código y contexto controlados junto a la causa original disponible.</summary>
    /// <param name="codigo">Código funcional del catálogo RBAC.</param>
    /// <param name="etapa">Etapa cerrada elegida por el servidor.</param>
    /// <param name="operacion">Operación cerrada elegida por el servidor.</param>
    /// <param name="cause">Causa interna original; nunca se serializa ni registra en crudo.</param>
    public RbacAdministracionException(string codigo, string etapa, string operacion, Exception? cause = null)
        : base(codigo, cause) { Codigo = codigo; Etapa = etapa; Operacion = operacion; }
}
