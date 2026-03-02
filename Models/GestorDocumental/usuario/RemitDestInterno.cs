using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MiApp.Models.Models.GestorDocumental.usuario
{
    [Table("remit_dest_interno")]
    public class RemitDestInterno
    {
        [Key]
        public int Id_Remit_Dest_Int { get; set; }

        [Required]
        public int Areas_Dep_Radicacion_Id_Areas_Dep { get; set; }

        [Required]
        [StringLength(100)]
        public required string Nombre_Remitente { get; set; }

        [Required]
        [StringLength(100)]
        public required string Cargo_Remite { get; set; }

        [Required]
        [StringLength(120)]
        public required string Login_Usuario { get; set; }

        [Required]
        [StringLength(20)]
        public required string Pasw_Usuario { get; set; }

        [Required]
        public int Estado_Usuario { get; set; }

        [StringLength(120)]
        public required string Correo_Electronico { get; set; }

        [StringLength(20)]
        public required string Telefono_Usuario { get; set; }

        public required byte[] Firma_Usuario { get; set; }

        public DateTime? Fecha_Creacion { get; set; }

        [Required]
        public int Cambio_Clave { get; set; }

        public required string Pasw_Encript { get; set; }

        [Required]
        public int Empresa_Gestion_Documental_Id_Empresa { get; set; }

        [Required]
        public int Relacion_Workflow { get; set; }

        [Required]
        public int Id_Sedes_Empresa { get; set; }

        [Required]
        public int Relacion_Da { get; set; }

        [Required]
        [StringLength(120)]
        public required string Relacion_Workflow_Login { get; set; }

        [Required]
        [StringLength(120)]
        public required string Relacion_Da_Login { get; set; }

        [Required]
        public int Relacion_Id_Usuario_Radicacion { get; set; }

        [Required]
        [StringLength(120)]
        public required string Relacion_Login_Radicacion { get; set; }

        [Required]
        public int Estado_Usuario_Para_Gestion_Respuesta { get; set; }

        [Required]
        public int Estado_Usuario_Para_Gestion_Pqr { get; set; }

        [StringLength(20)]
        public required string Identificacion { get; set; }

        [StringLength(120)]
        public required string Direccion { get; set; }
        public DateTime? Fecha_Limite_Acceso { get; set; }

       
        [Required]
        public int Relacion_Workflow_Extend { get; set; }

        [Required]
        [StringLength(120)]
        public required string Relacion_Workflow_Login_Extend { get; set; }
        [Required]
        public int estado_radicacion_correspondencia { get; set; }
        [Required]
        public int estado_reasignacion_correspondencia { get; set; }
    }
}
