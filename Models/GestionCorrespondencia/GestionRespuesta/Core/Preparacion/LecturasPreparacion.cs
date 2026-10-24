namespace MiApp.Models.Models.GestionCorrespondencia.GestionRespuesta.Core.Preparacion;

// Proyecciones de lectura; no crean tablas ni representan contratos HTTP.
public sealed class ContextoPreparacionRow
{
    public long IdRespuesta { get; set; }
    public long? IdTarea { get; set; }
    public int? IdRuta { get; set; }
    public int IdResponsable { get; set; }
    public int? IdPropietario { get; set; }
    public int IdArea { get; set; }
    public int? IdPlantilla { get; set; }
    public int? IdDestinatario { get; set; }
    public string? Radicado { get; set; }
    public string? Destinatario { get; set; }
    public DateTime FechaVence { get; set; }
    public long? IdDocumento { get; set; }
    public DateTime? Actualizado { get; set; }
}

public sealed class IdentidadPreparacionRow
{
    public int Id { get; set; }
    public int IdArea { get; set; }
    public int IdEmpresa { get; set; }
    public string Nombre { get; set; } = "";
    public string Cargo { get; set; } = "";
}

public sealed class PlantillaPreparacionRow
{
    public string Nombre { get; set; } = "";
    public int? IdEmpresa { get; set; }
}

public sealed class TramitePreparacionRow
{
    public int IdTipoDocumento { get; set; }
}

public sealed class PoliticaPreparacionRow
{
    public int? Canal { get; set; }
    public int? FirmaDigital { get; set; }
    public int? CorreoCertificado { get; set; }
}

public sealed class SolicitudPreparacionRow
{
    public long Id { get; set; }
    public int Estado { get; set; }
    public DateTime FechaSolicitud { get; set; }
    public DateTime? FechaDecision { get; set; }
}

public sealed class UltimoFirmantePreparacionRow
{
    public long Id { get; set; }
}

public enum LecturaPreparacion { Contexto, Identidad, Plantilla, Tramite, Politica, Aprobacion, Firmas, Tipos, Correo, Version }

// Causa solo interna: nunca serializar ni registrar la excepción del proveedor.
public sealed class LecturaPreparacionException(LecturaPreparacion operation, Exception? cause = null)
    : InvalidOperationException("Falló una lectura de preparación.", cause)
{
    public LecturaPreparacion Operation { get; } = operation;
}
