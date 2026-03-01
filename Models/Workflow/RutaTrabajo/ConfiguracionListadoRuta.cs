using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiApp.Models.Models.Workflow.RutaTrabajo
{
    [Table("configuracion_listado_ruta")]
    public class ConfiguracionListadoRuta
    {
        [Key]
        public int Id_Configuracion { get; set; }

        [Key]
        public int Rutas_Workflow_id_Ruta { get; set; }

        public int? id_Campo { get; set; }

        [Required]
        [StringLength(45)]
        public string Nombre_Campo { get; set; } = string.Empty;

        [Required]
        [StringLength(45)]
        public string Tipo_Campo { get; set; } = string.Empty;

        [Required]
        public int Lista_Tarea { get; set; }

        [Required]
        public int Ordena_Tarea { get; set; }

        [Required]
        public int Prioridad { get; set; }

        [Required]
        public int campo_radicado { get; set; }

        [Required]
        public int campo_tramite { get; set; }

        [Required]
        public int campo_fecha_vence { get; set; }

        [Required]
        public int Campo_beneficiario { get; set; }

        [Required]
        public int Lista_gestion_tamite { get; set; }

        [Required]
        public int Orden_lista_gestion_tamite { get; set; }

        [Required]
        public int campo_codigo_barras { get; set; }
    }
}
