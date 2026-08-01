namespace MiApp.Models.Models.Radicacion.PlantillaValidacion
{
    public sealed class TerceroReglaDuplicidad
    {
        public int IdReglaDuplicidad { get; set; }
        public int IdPlantillaValidacion { get; set; }
        public string CodigoRegla { get; set; } = string.Empty;
        public string NombreRegla { get; set; } = string.Empty;
        public string TipoRegla { get; set; } = string.Empty;
        public string Accion { get; set; } = string.Empty;
        public int Prioridad { get; set; }
        public int Estado { get; set; }
        public List<TerceroReglaDuplicidadCampo> Campos { get; set; } = new();
    }

    public sealed class TerceroReglaDuplicidadCampo
    {
        public int IdReglaDuplicidadCampo { get; set; }
        public int IdReglaDuplicidad { get; set; }
        public int IdCampoPlantilla { get; set; }
        public string NombreCampo { get; set; } = string.Empty;
        public int OrdenCampo { get; set; }
        public string CodigoNormalizador { get; set; } = string.Empty;
        public string CodigoComparador { get; set; } = string.Empty;
        public int RequiereUnicoCampo { get; set; }
        public int Peso { get; set; }
        public int Estado { get; set; }
    }

    public sealed class TerceroDuplicidadConsultaCampo
    {
        public string NombreCampo { get; set; } = string.Empty;
        public object? Valor { get; set; }
    }

    public sealed class TerceroDuplicidadCandidateRow
    {
        public object? IdRegistro { get; set; }
        public Dictionary<string, object?> Valores { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    }
}
