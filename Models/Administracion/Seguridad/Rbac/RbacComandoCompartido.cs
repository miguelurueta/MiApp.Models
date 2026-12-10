using System.Text.Json.Serialization;
namespace MiApp.Models.Models.Administracion.Seguridad.Rbac;

/// <summary>Contrato interno de comando para SCRUM-505/506; nunca es un actor o ámbito proporcionado por HTTP.</summary>
public sealed class RbacComandoCompartido
{
    public Guid Clave { get; init; }
    public string Familia { get; init; } = "";
    public string Operacion { get; init; } = "";
    public string PerfilCodigo { get; init; } = "";
    public string? PermisoCodigo { get; init; }
    public uint? DestinatarioId { get; init; }
    public string Motivo { get; init; } = "";
    public string EstadoEsperado { get; init; } = "";
    public string? Nombre { get; init; }
    public string? Descripcion { get; init; }
    public string? NombreEsperado { get; init; }
    public string? DescripcionEsperada { get; init; }
    /// <summary>Huella revisada para cuatro comandos; null se omite para conservar huellas de contratos anteriores.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? HuellaImpactoEsperada { get; init; }
}

/// <summary>Resultado contractual mínimo durable, sin body, motivo privado, tokens o proyecciones de persona.</summary>
public sealed class RbacResultadoComando
{
    public uint PerfilId { get; init; }
    public bool CambioAplicado { get; init; }
    public string EstadoAnterior { get; init; } = "";
    public string EstadoActual { get; init; } = "";
    public int EstadoHttp { get; init; } = 200;
    public int UsuariosAfectados { get; init; }
    public bool RequiereNuevoLogin { get; init; }
}

/// <summary>Resultado durable más indicador de reproducción; la key nunca sustituye reautorización.</summary>
/// <param name="Resultado">Resultado confirmado o recuperado del evento.</param>
/// <param name="Reproducido">Indica que no se volvió a ejecutar la mutación.</param>
public sealed record RbacComandoConfirmado(RbacResultadoComando Resultado, bool Reproducido);
