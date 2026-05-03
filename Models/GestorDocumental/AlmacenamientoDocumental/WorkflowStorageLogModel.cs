using System;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class WorkflowStorageLogModel
    {
        public long IdAlmacen { get; init; }
        public string DescripcionOperacion { get; init; } = "Registra";
        public string UsuarioOperacion { get; init; } = string.Empty;
        public DateTime FechaTransaccion { get; init; }
        public string RutaDocumento { get; init; } = string.Empty;
        public string ModuloRegistro { get; init; } = "WORKFLOW";
        public string NombreGabinete { get; init; } = string.Empty;
        public string Campos { get; init; } = string.Empty;
        public string IpTransaccion { get; init; } = string.Empty;
        public TimeSpan HoraRegistro { get; init; }
        public string? Radicado { get; init; }
        public long IdTareaWorkflow { get; init; }
        public int IdRutaWorkflow { get; init; }
        public string UsuarioPropietario { get; init; } = string.Empty;
        public string? TipologiaDocumental { get; init; }
    }
}
