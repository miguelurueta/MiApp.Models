using MiApp.Models.Models.Radicacion.ResolucionDocumental;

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
        public int? CampoSistema { get; set; }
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
        public int? CampoSistema { get; set; }
        public string ComportamientoCampo { get; set; } = string.Empty;
    }

    public sealed class ConsultaPreviaRadicadoQuery
    {
        /// <summary>Configuración acreditada por el backend para esta lectura; no forma parte del request HTTP.</summary>
        public PlantillaDocumentalRadicacion? PlantillaResuelta { get; set; }
        /// <summary>Alias autenticado bajo el que se obtuvo la configuración, para evitar reutilizar otro contexto.</summary>
        public string? AliasResuelto { get; set; }
        public long IdPlantilla { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 25;
        public string Search { get; set; } = string.Empty;
        public ConsultaPreviaRadicadoSortNormalizado Sort { get; set; } = new();
        public IReadOnlyList<ConsultaPreviaRadicadoFiltroNormalizado> Filtros { get; set; } = [];
        public IReadOnlyList<ConsultaPreviaRadicadoCampoPermitido> SearchFields { get; set; } = [];
        public IReadOnlyList<ConsultaPreviaRadicadoCampoPermitido> CamposPermitidos { get; set; } = [];
    }

    public sealed class ConsultaPreviaRadicadoFiltroNormalizado
    {
        /// <summary>Strings ID/texto de una única opción acreditada; sólo los construye el backend.</summary>
        public IReadOnlyList<string> ValoresEquivalentes { get; set; } = [];
        public string NombreCanonico { get; set; } = string.Empty;
        public string Columna { get; set; } = string.Empty;
        public string Operador { get; set; } = "contains";
        public object? Valor { get; set; }
        public object? ValorDesde { get; set; }
        public object? ValorHasta { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoSortNormalizado
    {
        public string NombreCanonico { get; set; } = "radicado";
        public string Columna { get; set; } = "CONSECUTIVO_RADICADO";
        public string Direction { get; set; } = "DESC";
    }

    public sealed class ConsultaPreviaRadicadoCampoPermitido
    {
        /// <summary>Identifica un campo de selección configurado y autorizado por la política de Consulta Previa.</summary>
        public bool EsSeleccion { get; set; }
        public string NombreCampo { get; set; } = string.Empty;
        public string NombreCanonico { get; set; } = string.Empty;
        public string Columna { get; set; } = string.Empty;
        public string Etiqueta { get; set; } = string.Empty;
        public string TipoDato { get; set; } = "text";
        public int Orden { get; set; }
        public bool Visible { get; set; }
        public bool Consultable { get; set; } = true;
        public bool Sortable { get; set; } = true;
        public bool Filterable { get; set; } = true;
        public bool EsFijo { get; set; }
        public string Origen { get; set; } = "plantilla";
    }

    public sealed class ConsultaPreviaRadicadoRowModel
    {
        public string Id { get; set; } = string.Empty;
        public Dictionary<string, object?> Values { get; set; } = [];
        public Dictionary<string, object?> Meta { get; set; } = [];
    }

    public sealed class ConsultaPreviaRadicadoQueryResult
    {
        public IReadOnlyList<ConsultaPreviaRadicadoRowModel> Rows { get; set; } = [];
        public int Total { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoAutocompleteQuery
    {
        /// <summary>Tabla y dirección de la plantilla acreditadas antes de consultar sugerencias.</summary>
        public PlantillaDocumentalRadicacion? PlantillaResuelta { get; set; }
        /// <summary>Alias autenticado de la resolución documental aportada por el servicio.</summary>
        public string? AliasResuelto { get; set; }
        public long IdPlantilla { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Texto { get; set; } = string.Empty;
        public int Limite { get; set; }
        public ConsultaPreviaRadicadoCampoPermitido Campo { get; set; } = new();
    }

    public sealed class ConsultaPreviaRadicadoAutocompleteResult
    {
        public IReadOnlyList<string> Values { get; set; } = [];
        public bool HasMore { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoAutocompleteRow
    {
        public object? Value { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoDetalleQuery
    {
        /// <summary>Identidad persistida contrastada antes de proyectar el detalle del documento.</summary>
        public IdentidadDocumentalRadicacion? IdentidadResuelta { get; set; }
        /// <summary>Alias autenticado al que corresponde la identidad resuelta.</summary>
        public string? AliasResuelto { get; set; }
        public string Radicado { get; set; } = string.Empty;
        public long IdPlantilla { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public IReadOnlyList<ConsultaPreviaRadicadoCampoPermitido> CamposPermitidos { get; set; } = [];
    }

    public sealed class ConsultaPreviaRadicadoDetalleCampoModel
    {
        public string NombreCampo { get; set; } = string.Empty;
        public string NombreCanonico { get; set; } = string.Empty;
        public string Etiqueta { get; set; } = string.Empty;
        public object? Valor { get; set; }
        public string TipoDato { get; set; } = "text";
        public int Orden { get; set; }
        public bool Visible { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoDetalleResult
    {
        public bool Found { get; set; }
        public string Radicado { get; set; } = string.Empty;
        public long? IdRadicado { get; set; }
        public long IdPlantilla { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string NombrePlantilla { get; set; } = string.Empty;
        public string? CodigoBarras { get; set; }
        public long? IdExpedienteActual { get; set; }
        public long? IdEstadoRadicado { get; set; }
        public long? IdTarea { get; set; }
        public IReadOnlyList<ConsultaPreviaRadicadoDetalleCampoModel> Campos { get; set; } = [];
    }

    public sealed class ConsultaPreviaRadicadoCopiarDatosCommand
    {
        public string RadicadoOrigen { get; set; } = string.Empty;
        public long IdPlantillaOrigen { get; set; }
        public long IdPlantillaDestino { get; set; }
        public string TipoDestino { get; set; } = string.Empty;
        public string Modo { get; set; } = string.Empty;
        public IReadOnlyDictionary<string, object?> CamposDestinoActuales { get; set; } =
            new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
    }

    public sealed class ConsultaPreviaRadicadoCampoCopiableModel
    {
        public string NombreCampoOrigen { get; set; } = string.Empty;
        public string NombreCampoDestino { get; set; } = string.Empty;
        public string NombreCanonico { get; set; } = string.Empty;
        public string Etiqueta { get; set; } = string.Empty;
        public object? Valor { get; set; }
        public ConsultaPreviaRadicadoCampoReferenciaModel? Referencia { get; set; }
        public string Estrategia { get; set; } = "copiar";
        public bool SobrescribeValorExistente { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoCampoReferenciaModel
    {
        public string Rol { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public long Id { get; set; }
        public string NombreCampoIdDestino { get; set; } = string.Empty;
    }

    public sealed class ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel
    {
        /// <summary>Identidad acreditada por configuración, índice y documento; no se publica en el preview.</summary>
        public IdentidadDocumentalRadicacion? IdentidadDocumental { get; set; }
        /// <summary>Alias autenticado al que pertenecen documento y referencias.</summary>
        public string AliasDa { get; set; } = string.Empty;
        /// <summary>Indica que existe un mapeo de roles respaldado por el escritor del contexto.</summary>
        public bool MapeoAcreditado { get; set; }
        /// <summary>Nombre del catálogo externo consultado por el ID acreditado; sólo contrasta coherencia y nunca busca identidad por texto.</summary>
        public string? NombreTerceroExterno { get; set; }
        /// <summary>Clave primaria de la fila proyectada, contrastada con el detalle previo.</summary>
        public long IdRadicado { get; set; }
        /// <summary>Plantilla de la fila; no se deduce de su modalidad.</summary>
        public long IdPlantilla { get; set; }
        /// <summary>Consecutivo completo proyectado junto con los IDs.</summary>
        public string Radicado { get; set; } = string.Empty;
        /// <summary>Texto documental del remitente en el mismo estado leído que sus referencias.</summary>
        public string? RemitenteTexto { get; set; }
        /// <summary>Texto documental del destinatario; no se usa para buscar una persona por nombre.</summary>
        public string? DestinatarioTexto { get; set; }

        public long? IdTerceroExterno { get; set; }
        public long? IdRemitenteInterno { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoCampoNoMapeadoModel
    {
        public string NombreCampoOrigen { get; set; } = string.Empty;
        public string? NombreCanonico { get; set; }
        public string Etiqueta { get; set; } = string.Empty;
        public string Motivo { get; set; } = string.Empty;
    }

    public sealed class ConsultaPreviaRadicadoCopiarDatosResult
    {
        public IReadOnlyList<ConsultaPreviaRadicadoCampoCopiableModel> Campos { get; set; } = [];
        public IReadOnlyList<ConsultaPreviaRadicadoCampoNoMapeadoModel> CamposNoMapeados { get; set; } = [];
        public bool RequiereConfirmacionSobrescritura { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoRelacionRadicadoModel
    {
        /// <summary>Identidad contrastada con índice/configuración/fila; sólo circula dentro del backend.</summary>
        public IdentidadDocumentalRadicacion? IdentidadDocumental { get; set; }
        /// <summary>Alias autenticado que se acreditó al resolver la identidad.</summary>
        public string AliasDa { get; set; } = string.Empty;
        public bool Found { get; set; }
        public long IdRadicado { get; set; }
        public long IdPlantilla { get; set; }
        public string Radicado { get; set; } = string.Empty;
        public long? IdExpediente { get; set; }
        public string? CodigoExpediente { get; set; }
        public int TipoRadicadoPlantilla { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoAnexarExpedienteCommand
    {
        /// <summary>Origen preparado que la escritura debe revalidar sin sustituir su identidad.</summary>
        public IdentidadDocumentalRadicacion? IdentidadOrigen { get; set; }
        /// <summary>Destino preparado, independiente de tabla o modalidad del origen.</summary>
        public IdentidadDocumentalRadicacion? IdentidadDestino { get; set; }
        /// <summary>Contexto autenticado al que pertenecen las identidades preparadas.</summary>
        public string AliasDa { get; set; } = string.Empty;
        public string RadicadoOrigen { get; set; } = string.Empty;
        public string? RadicadoDestino { get; set; }
        public long? IdRadicacionTemporal { get; set; }
        public long IdExpediente { get; set; }
        public string CodigoExpediente { get; set; } = string.Empty;
        public string Modo { get; set; } = string.Empty;
        public bool Confirmar { get; set; }
        public long UsuarioId { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoRelacionCommand
    {
        /// <summary>Origen preparado que la escritura debe revalidar sin sustituir su identidad.</summary>
        public IdentidadDocumentalRadicacion? IdentidadOrigen { get; set; }
        /// <summary>Destino preparado, independiente de tabla o modalidad del origen.</summary>
        public IdentidadDocumentalRadicacion? IdentidadDestino { get; set; }
        /// <summary>Contexto autenticado al que pertenecen las identidades preparadas.</summary>
        public string AliasDa { get; set; } = string.Empty;
        public string RadicadoOrigen { get; set; } = string.Empty;
        public string? RadicadoDestino { get; set; }
        public long? IdRadicacionTemporal { get; set; }
        public string Modo { get; set; } = string.Empty;
        public string TipoRelacion { get; set; } = string.Empty;
        public bool Confirmar { get; set; }
        public long UsuarioId { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoRelacionOperacionModel
    {
        public string Operacion { get; set; } = string.Empty;
        public string Tabla { get; set; } = string.Empty;
        public string Modo { get; set; } = string.Empty;
        public string TipoRelacion { get; set; } = string.Empty;
        public bool Aplicado { get; set; }
        public bool DuplicadoEvitado { get; set; }
        public int TotalRelaciones { get; set; }
    }

    public sealed class ConsultaPreviaRadicadoRelacionResult
    {
        public bool Aplicado { get; set; }
        public bool RequiereConfirmacion { get; set; }
        public bool DuplicadoEvitado { get; set; }
        public int TotalRelaciones { get; set; }
        public long? IdExpediente { get; set; }
        public string? CodigoExpediente { get; set; }
    }
}
