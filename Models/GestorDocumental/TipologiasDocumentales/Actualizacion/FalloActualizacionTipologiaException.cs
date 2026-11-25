namespace MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;

/// <summary>Transporta el rechazo funcional y la causa interna sin confundirlos con el diagnóstico público.</summary>
public sealed class FalloActualizacionTipologiaException : Exception
{
    public string Codigo { get; }
    public string Etapa { get; }
    public string Operacion { get; }
    public string? CodigoTecnico { get; }
    public string? MensajeInterno { get; }
    [System.Text.Json.Serialization.JsonIgnore]
    public IReadOnlyList<Exception> FallosSecundarios { get; }

    /// <summary>Conserva tanto excepciones como resultados fallidos del motor para su traducción segura.</summary>
    /// <param name="codigo">Código funcional estable TIPDOC-UPD definido para este recorrido.</param>
    /// <param name="etapa">Etapa controlada por servidor, sin datos del documento.</param>
    /// <param name="operacion">Nombre controlado de la operación que falló.</param>
    /// <param name="causa">Excepción original cuando el motor la conserva.</param>
    /// <param name="mensajeInterno">Diagnóstico del resultado fallido; no se publica ni se registra sin sanitización.</param>
    /// <param name="codigoTecnico">Código del proveedor acreditado o null cuando se desconoce.</param>
    /// <param name="fallosSecundarios">Fallos de cierre/rollback/restauración conservados separadamente de la causa principal.</param>
    public FalloActualizacionTipologiaException(string codigo, string etapa, string operacion,
        Exception? causa = null, string? mensajeInterno = null, string? codigoTecnico = null,
        IReadOnlyList<Exception>? fallosSecundarios = null)
        : base(codigo, causa)
    {
        Codigo = codigo;
        Etapa = etapa;
        Operacion = operacion;
        CodigoTecnico = codigoTecnico;
        MensajeInterno = mensajeInterno;
        FallosSecundarios = fallosSecundarios?.ToArray() ?? [];
    }
}

/// <summary>Proyecta las dos columnas necesarias de la configuración existente, sin valores permisivos por defecto.</summary>
public sealed class PoliticaRetiradaTipologiaRow
{
    public long? IdConfiguracion { get; init; }
    public int? ExigeTipologia { get; init; }
}
