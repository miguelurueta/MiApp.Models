namespace MiApp.Models.Models.Radicacion.Tramite
{
    /// <summary>
    /// Proyeccion read-only del estado de radicacion requerido para generar rotulo.
    /// </summary>
    public sealed class RotuloRadicacionRegistroRow
    {
        public long IdEstadoRadicado { get; set; }
        public long? IdRadicado { get; set; }
        public string? ConsecutivoRadicado { get; set; }
        public string? CodigoBarras { get; set; }
        public int IdUsuarioRadicador { get; set; }
        public int IdPlantilla { get; set; }
        public string? NombrePlantillaRadicado { get; set; }
    }

    /// <summary>
    /// Configuracion legacy de la tabla plantilla_impresion_radicacion.
    /// </summary>
    public sealed class PlantillaImpresionRadicacion
    {
        public int SystemPlantillaRadicadoIdPlantilla { get; set; }
        public string? CampoPlantilla { get; set; }
        public int OrdenCampo { get; set; }
        public string? TipoLetra { get; set; }
        public int? TamanoLetra { get; set; }
        public decimal? EjeX { get; set; }
        public decimal? EjeY { get; set; }
        public int? MaxNumeroCaracteres { get; set; }
        public int EstadoCampo { get; set; }
    }

    /// <summary>
    /// Campo final listo para renderizar en el rotulo.
    /// </summary>
    public sealed class RotuloRadicacionCampo
    {
        public required string CampoPlantilla { get; set; }
        public required string Valor { get; set; }
        public int OrdenCampo { get; set; }
        public string? TipoLetra { get; set; }
        public int? TamanoLetra { get; set; }
        public decimal? EjeX { get; set; }
        public decimal? EjeY { get; set; }
        public int? MaxNumeroCaracteres { get; set; }
    }

    /// <summary>
    /// Datos consolidados para generar el PDF del rotulo.
    /// </summary>
    public sealed class RotuloRadicacionData
    {
        public long IdEstadoRadicado { get; set; }
        public long? IdRadicado { get; set; }
        public int IdPlantilla { get; set; }
        public required string ConsecutivoRadicado { get; set; }
        public string? CodigoBarras { get; set; }
        public required string NombrePlantillaRadicado { get; set; }
        public IReadOnlyList<RotuloRadicacionCampo> Campos { get; set; } = [];
    }

    public sealed class RotuloRadicacionEmpresaRow
    {
        public string? NombreEmpresa { get; set; }
    }

    public sealed class RotuloRadicacionRegistroGeneralRow
    {
        public string? ConsecutivoRadicado { get; set; }
        public string? CodigoBarras { get; set; }
        public string? NombrePlantillaRadicado { get; set; }
    }

    public sealed class RotuloRadicacionPlantillaIdRow
    {
        public int IdPlantilla { get; set; }
    }

    /// <summary>
    /// Fila dinamica usada para proyectar hasta 64 campos de la plantilla de radicacion.
    /// </summary>
    public sealed class RotuloRadicacionDynamicValueRow
    {
        public string? Campo00 { get; set; }
        public string? Campo01 { get; set; }
        public string? Campo02 { get; set; }
        public string? Campo03 { get; set; }
        public string? Campo04 { get; set; }
        public string? Campo05 { get; set; }
        public string? Campo06 { get; set; }
        public string? Campo07 { get; set; }
        public string? Campo08 { get; set; }
        public string? Campo09 { get; set; }
        public string? Campo10 { get; set; }
        public string? Campo11 { get; set; }
        public string? Campo12 { get; set; }
        public string? Campo13 { get; set; }
        public string? Campo14 { get; set; }
        public string? Campo15 { get; set; }
        public string? Campo16 { get; set; }
        public string? Campo17 { get; set; }
        public string? Campo18 { get; set; }
        public string? Campo19 { get; set; }
        public string? Campo20 { get; set; }
        public string? Campo21 { get; set; }
        public string? Campo22 { get; set; }
        public string? Campo23 { get; set; }
        public string? Campo24 { get; set; }
        public string? Campo25 { get; set; }
        public string? Campo26 { get; set; }
        public string? Campo27 { get; set; }
        public string? Campo28 { get; set; }
        public string? Campo29 { get; set; }
        public string? Campo30 { get; set; }
        public string? Campo31 { get; set; }
        public string? Campo32 { get; set; }
        public string? Campo33 { get; set; }
        public string? Campo34 { get; set; }
        public string? Campo35 { get; set; }
        public string? Campo36 { get; set; }
        public string? Campo37 { get; set; }
        public string? Campo38 { get; set; }
        public string? Campo39 { get; set; }
        public string? Campo40 { get; set; }
        public string? Campo41 { get; set; }
        public string? Campo42 { get; set; }
        public string? Campo43 { get; set; }
        public string? Campo44 { get; set; }
        public string? Campo45 { get; set; }
        public string? Campo46 { get; set; }
        public string? Campo47 { get; set; }
        public string? Campo48 { get; set; }
        public string? Campo49 { get; set; }
        public string? Campo50 { get; set; }
        public string? Campo51 { get; set; }
        public string? Campo52 { get; set; }
        public string? Campo53 { get; set; }
        public string? Campo54 { get; set; }
        public string? Campo55 { get; set; }
        public string? Campo56 { get; set; }
        public string? Campo57 { get; set; }
        public string? Campo58 { get; set; }
        public string? Campo59 { get; set; }
        public string? Campo60 { get; set; }
        public string? Campo61 { get; set; }
        public string? Campo62 { get; set; }
        public string? Campo63 { get; set; }

        public string Get(int index) => index switch
        {
            0 => Campo00 ?? string.Empty,
            1 => Campo01 ?? string.Empty,
            2 => Campo02 ?? string.Empty,
            3 => Campo03 ?? string.Empty,
            4 => Campo04 ?? string.Empty,
            5 => Campo05 ?? string.Empty,
            6 => Campo06 ?? string.Empty,
            7 => Campo07 ?? string.Empty,
            8 => Campo08 ?? string.Empty,
            9 => Campo09 ?? string.Empty,
            10 => Campo10 ?? string.Empty,
            11 => Campo11 ?? string.Empty,
            12 => Campo12 ?? string.Empty,
            13 => Campo13 ?? string.Empty,
            14 => Campo14 ?? string.Empty,
            15 => Campo15 ?? string.Empty,
            16 => Campo16 ?? string.Empty,
            17 => Campo17 ?? string.Empty,
            18 => Campo18 ?? string.Empty,
            19 => Campo19 ?? string.Empty,
            20 => Campo20 ?? string.Empty,
            21 => Campo21 ?? string.Empty,
            22 => Campo22 ?? string.Empty,
            23 => Campo23 ?? string.Empty,
            24 => Campo24 ?? string.Empty,
            25 => Campo25 ?? string.Empty,
            26 => Campo26 ?? string.Empty,
            27 => Campo27 ?? string.Empty,
            28 => Campo28 ?? string.Empty,
            29 => Campo29 ?? string.Empty,
            30 => Campo30 ?? string.Empty,
            31 => Campo31 ?? string.Empty,
            32 => Campo32 ?? string.Empty,
            33 => Campo33 ?? string.Empty,
            34 => Campo34 ?? string.Empty,
            35 => Campo35 ?? string.Empty,
            36 => Campo36 ?? string.Empty,
            37 => Campo37 ?? string.Empty,
            38 => Campo38 ?? string.Empty,
            39 => Campo39 ?? string.Empty,
            40 => Campo40 ?? string.Empty,
            41 => Campo41 ?? string.Empty,
            42 => Campo42 ?? string.Empty,
            43 => Campo43 ?? string.Empty,
            44 => Campo44 ?? string.Empty,
            45 => Campo45 ?? string.Empty,
            46 => Campo46 ?? string.Empty,
            47 => Campo47 ?? string.Empty,
            48 => Campo48 ?? string.Empty,
            49 => Campo49 ?? string.Empty,
            50 => Campo50 ?? string.Empty,
            51 => Campo51 ?? string.Empty,
            52 => Campo52 ?? string.Empty,
            53 => Campo53 ?? string.Empty,
            54 => Campo54 ?? string.Empty,
            55 => Campo55 ?? string.Empty,
            56 => Campo56 ?? string.Empty,
            57 => Campo57 ?? string.Empty,
            58 => Campo58 ?? string.Empty,
            59 => Campo59 ?? string.Empty,
            60 => Campo60 ?? string.Empty,
            61 => Campo61 ?? string.Empty,
            62 => Campo62 ?? string.Empty,
            63 => Campo63 ?? string.Empty,
            _ => string.Empty
        };
    }
}
