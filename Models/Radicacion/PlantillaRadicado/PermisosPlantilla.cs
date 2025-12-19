using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Radicacion.PlantillaRadicado
{
    [Table("permisos_plantilla")]
    public class PermisosPlantilla
    {
        // 🔹 Llave compuesta
        [Key]
        [Column(Order = 1)]
        [Required]
        public int Usuario_Radicador_id_usuario { get; set; }

        [Key]
        [Column(Order = 2)]
        [Required]
        public int System_Plantilla_Radicado_id_Plantilla { get; set; }

        [Required]
        public int Permiso_Radicado { get; set; }

        [Required]
        public int Permiso_Adicionar_Dest_Interno { get; set; }

        [Required]
        public int Permiso_Consulta { get; set; }

        [Required]
        public int Permiso_Eidta_Radicado { get; set; }

        [Required]
        public int Permiso_Elimina_Radicado { get; set; }

        [Required]
        public int Permiso_Generar_Guia { get; set; }

        [Required]
        public int Permiso_Imprimir_Guia { get; set; }

        [Required]
        public int Permiso_Eliminar_Guia { get; set; }

        [Required]
        public int Permiso_Editar_Guia { get; set; }

        [Required]
        public int Permiso_remision_correspondencia_interna { get; set; }
    }
}

