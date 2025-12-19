using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Radicacion.TipoTramite
{
    [Table("ra_restri_relacion_tramite")]
    public class RaRestriRelacionTramite
    {
        [Key]
        [Column("idRestriRelacionTramite")]
        public int idRestriRelacionTramite { get; set; }

        [Required]
        [Column("tipo_doc_entrante_id_Tipo_Doc_Entrante")]
        public uint tipo_doc_entrante_id_Tipo_Doc_Entrante { get; set; }

        [Required]
        [Column("ra_restri_dest_interno_IdRestriTipoDestInterno")]
        public uint ra_restri_dest_interno_IdRestriTipoDestInterno { get; set; }

        [Required]
        [Column("FechaRegistro")]
        public DateTime FechaRegistro { get; set; }
    }
}

