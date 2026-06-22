using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.GestionCorrespondencia.Core
{
    [Table("ra_respuesta_radicado")]
    public class RaRespuestaRadicado
    {
        [Key]
        [Column("IdRespuestaRadicado")]
        public int IdRespuestaRadicado { get; set; }

        [Column("IdRemitDestInt")]
        public int IdRemitDestInt { get; set; }

        [Column("IdArea")]
        public int IdArea { get; set; }

        [Column("SystemPlantillaRadicadoIdPlantilla")]
        public int? SystemPlantillaRadicadoIdPlantilla { get; set; }

        [Column("Radicado")]
        public string? Radicado { get; set; }

        [Column("IdRutaWf")]
        public int? IdRutaWf { get; set; }

        [Column("IdTareaWf")]
        public long? IdTareaWf { get; set; }

        [Column("FechaRegistro")]
        public DateTime FechaRegistro { get; set; }

        [Column("FechaVence")]
        public DateTime FechaVence { get; set; }

        [Column("FechaRespueta")]
        public DateTime? FechaRespueta { get; set; }

        [Column("HoraRespuesta")]
        public string? HoraRespuesta { get; set; }

        [Column("TiempoRespuesta")]
        public long? TiempoRespuesta { get; set; }

        [Column("RadicadoRespuesta")]
        public string? RadicadoRespuesta { get; set; }

        [Column("MedioEnvio")]
        public string? MedioEnvio { get; set; }

        [Column("EmpresaEnvio")]
        public string? EmpresaEnvio { get; set; }

        [Column("GuiaEnvio")]
        public string? GuiaEnvio { get; set; }

        [Column("FechaEnvio")]
        public DateTime? FechaEnvio { get; set; }

        [Column("HoraEnvio")]
        public string? HoraEnvio { get; set; }

        [Column("IdUsuarioRadicado")]
        public int? IdUsuarioRadicado { get; set; }

        [Column("IdImagen")]
        public long? IdImagen { get; set; }

        [Column("Gabinete")]
        public string? Gabinete { get; set; }

        [Column("NotaRespuesta")]
        public string? NotaRespuesta { get; set; }

        [Column("FechaReciboFisico")]
        public DateTime? FechaReciboFisico { get; set; }

        [Column("HoraReciboFisico")]
        public string? HoraReciboFisico { get; set; }

        [Column("Destinatario")]
        public string? Destinatario { get; set; }

        [Column("DireccionDestinatario")]
        public string? DireccionDestinatario { get; set; }

        [Column("TramiteDocumento")]
        public string? TramiteDocumento { get; set; }

        [Column("EstadoEnvio")]
        public int? EstadoEnvio { get; set; }

        [Column("EstadoRespuesta")]
        public int? EstadoRespuesta { get; set; }

        [Column("IdUsuarioGestionPropietario")]
        public int? IdUsuarioGestionPropietario { get; set; }

        [Column("CodigoDestExterno")]
        public int? CodigoDestExterno { get; set; }

        [Column("Asunto")]
        public string? Asunto { get; set; }

        [Column("AreaResponsable")]
        public string? AreaResponsable { get; set; }

        [Column("CargoResponsable")]
        public string? CargoResponsable { get; set; }

        [Column("UsuarioResponsable")]
        public string? UsuarioResponsable { get; set; }

        [Column("IdImagenRespuesta")]
        public long? IdImagenRespuesta { get; set; }

        [Column("GabineteRespuesta")]
        public string? GabineteRespuesta { get; set; }

        [Column("IdUsuarioGestionEnvia")]
        public int? IdUsuarioGestionEnvia { get; set; }

        [Column("IdUsuarioGestionArchiva")]
        public int? IdUsuarioGestionArchiva { get; set; }

        [Column("NumeroGuiaInterna")]
        public int? NumeroGuiaInterna { get; set; }

        [Column("EstadoEnvioCorreo")]
        public int EstadoEnvioCorreo { get; set; }

        [Column("TipoRespuestaElabUsuario")]
        public int TipoRespuestaElabUsuario { get; set; }

        [Column("EstadoAprobacion")]
        public int? EstadoAprobacion { get; set; }

        [Column("TiempoRespuestaAprobacion")]
        public long? TiempoRespuestaAprobacion { get; set; }

        [Column("NotaSolicitud")]
        public string? NotaSolicitud { get; set; }

        [Column("DescripcionEstadoAprobacion")]
        public string? DescripcionEstadoAprobacion { get; set; }

        [Column("FechaRegistroSolicitud")]
        public DateTime? FechaRegistroSolicitud { get; set; }

        [Column("FechaRegistroAprobacion")]
        public DateTime? FechaRegistroAprobacion { get; set; }

        [Column("IdSolicitudesAprobacionResp")]
        public int? IdSolicitudesAprobacionResp { get; set; }

        [Column("IdTipoDocRespuesta")]
        public int IdTipoDocRespuesta { get; set; }

        [Column("FechaRegistroEvioCorreo")]
        public DateTime? FechaRegistroEvioCorreo { get; set; }

        [Column("CorreoNotificacion")]
        public string? CorreoNotificacion { get; set; }

        [Column("FechaConfirmacionCorreoRecibido")]
        public DateTime? FechaConfirmacionCorreoRecibido { get; set; }

        [Column("IpConfirmacionCorreoRecibido")]
        public string? IpConfirmacionCorreoRecibido { get; set; }

        [Column("HuellaCorreoRecibido")]
        public string? HuellaCorreoRecibido { get; set; }

        [Required]
        [Column("TipoRespuesta")]
        public required string TipoRespuesta { get; set; }

        [Required]
        [Column("TipoRadicado")]
        public required string TipoRadicado { get; set; }

        [Column("IdTipoRadicado")]
        public int IdTipoRadicado { get; set; }
    }
}
