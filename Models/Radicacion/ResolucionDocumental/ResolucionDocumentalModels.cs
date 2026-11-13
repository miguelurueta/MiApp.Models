using MiApp.Models.Models.Radicacion.PlantillaRadicado;

namespace MiApp.Models.Models.Radicacion.ResolucionDocumental;

/// <summary>Distingue motivos internos sin transportar excepciones ni mensajes del proveedor.</summary>
public enum MotivoResolucionDocumental
{
    Ninguno,
    EntradaInvalida,
    ContextoInvalido,
    PlantillaNoEncontrada,
    TablaNoPermitida,
    EsquemaIncompatible,
    ReferenciaNoEncontrada,
    ReferenciaAmbigua,
    ReferenciaHuerfana,
    IdentidadInconsistente,
    FalloConsulta
}

/// <summary>Describe la tabla configurada de una plantilla, conservando dirección y estado histórico.</summary>
public sealed class PlantillaDocumentalRadicacion
{
    public int IdPlantilla { get; init; }
    public string Tabla { get; init; } = string.Empty;
    public DireccionPlantillaRadicacion Direccion { get; init; }
    public bool Activa { get; init; }
}

/// <summary>Identidad persistida contrastada entre configuración, índice y documento real.</summary>
public sealed class IdentidadDocumentalRadicacion
{
    public int IdPlantilla { get; init; }
    public long IdDocumento { get; init; }
    public string Consecutivo { get; init; } = string.Empty;
    public string Tabla { get; init; } = string.Empty;
    public DireccionPlantillaRadicacion Direccion { get; init; }
}

/// <summary>Resultado interno tipado; la causa técnica se conserva fuera del transporte, en el diagnóstico del llamador.</summary>
/// <typeparam name="T">Dato interno resuelto cuando el motivo es Ninguno.</typeparam>
public sealed class ResultadoResolucionDocumental<T> where T : class
{
    public T? Valor { get; init; }
    public MotivoResolucionDocumental Motivo { get; init; }
    public bool EsCorrecto => Motivo == MotivoResolucionDocumental.Ninguno && Valor is not null;
}
