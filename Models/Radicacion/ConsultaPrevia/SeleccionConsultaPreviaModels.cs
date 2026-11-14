namespace MiApp.Models.Models.Radicacion.ConsultaPrevia;

/// <summary>Registro del catálogo existente, limitado a un campo de una plantilla autenticada.</summary>
public sealed class RegistroSeleccionConsultaPrevia
{
    public long IdValor { get; set; }
    public string Texto { get; set; } = string.Empty;
}

/// <summary>Opción semántica sin duplicados públicos y sus representaciones históricas acreditadas.</summary>
public sealed class OpcionSeleccionConsultaPrevia
{
    public string Valor { get; init; } = string.Empty;
    public string Etiqueta { get; init; } = string.Empty;
    public IReadOnlyList<string> Equivalencias { get; init; } = [];
}
