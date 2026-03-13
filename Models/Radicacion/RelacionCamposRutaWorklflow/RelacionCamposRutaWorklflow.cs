namespace MiApp.Models.Models.Radicacion.RelacionCamposRutaWorklflow
{
    /// <summary>
    /// Representa la relacion de campos entre plantilla de radicacion y ruta de workflow.
    /// </summary>
    public sealed class RelacionCamposRutaWorklflow
    {
        public string NombreCampoPlantilla { get; set; } = string.Empty;
        public string TipoCampoPlantilla { get; set; } = string.Empty;
        public string DimensionCampoPlantilla { get; set; } = string.Empty;
        public string DatoCampoPlantilla { get; set; } = string.Empty;
        public string NombreCampoRuta { get; set; } = string.Empty;
        public string TipoCampoRuta { get; set; } = string.Empty;
        public string DimensionCampoRuta { get; set; } = string.Empty;
    }
}
