namespace MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;

/// <summary>Contiene el XML preparado en memoria; no representa reemplazo físico ni commit SQL.</summary>
/// <param name="Contenido">Representación preparada o copia exacta de los bytes originales cuando no cambia el texto.</param>
/// <param name="CambioAplicado">Indica una diferencia del texto; no acredita escritura física ni confirmación SQL.</param>
public sealed record ResultadoPreparacionXmlTipologia(byte[] Contenido, bool CambioAplicado);

/// <summary>Conserva la causa de una representación inválida sin publicar sus datos técnicos crudos.</summary>
public sealed class RepresentacionTipologiaInvalidaException : Exception
{
    /// <summary>Identifica el rechazo de consistencia y conserva una causa de lectura cuando existe.</summary>
    /// <param name="causa">Error interno opcional del parser; no debe enviarse a HTTP ni a logs sin sanitización.</param>
    public RepresentacionTipologiaInvalidaException(Exception? causa = null)
        : base("TIPDOC-UPD-RELATION-INCONSISTENT", causa)
    {
    }
}
