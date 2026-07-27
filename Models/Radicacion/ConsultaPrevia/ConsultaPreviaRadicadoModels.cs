namespace MiApp.Models.Models.Radicacion.ConsultaPrevia
{
    public sealed class ConsultaPreviaRadicadoEstructuraQuery
    {
        public long IdPlantilla { get; set; }
        public string Tipo { get; set; } = string.Empty;
    }

    public sealed class ConsultaPreviaRadicadoCampoMetadata
    {
        public long IdPlantilla { get; set; }
        public string NombreCampo { get; set; } = string.Empty;
        public string Etiqueta { get; set; } = string.Empty;
        public string TipoCampo { get; set; } = string.Empty;
        public string ComportamientoCampo { get; set; } = string.Empty;
        public int Orden { get; set; }
        public bool Visible { get; set; }
        public bool Requerido { get; set; }
        public int? LongitudMaxima { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoCampoNormalizado
    {
        public string NombreCampo { get; set; } = string.Empty;
        public string NombreCanonico { get; set; } = string.Empty;
        public string Etiqueta { get; set; } = string.Empty;
        public string TipoDato { get; set; } = "text";
        public string Operador { get; set; } = "contains";
        public int Orden { get; set; }
        public bool Visible { get; set; }
        public bool Requerido { get; set; }
        public bool PermiteRango { get; set; }
        public bool EsFijo { get; set; }
        public string Origen { get; set; } = "plantilla";
        public int? LongitudMaxima { get; set; }
    }
}
