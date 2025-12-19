using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Workflow.RutaTrabajo
{
  
    

    [Table("listado_actividades_workflow")]
    public class ListadoActividadesWorkflow
    {
        [Key]
        public int Id_Actividad { get; set; }

        [Required]
        public int Rutas_Workflow_id_Ruta { get; set; }

        [Required]
        public int Actividades_Generales_Workflow_Id_Actividad_General { get; set; }

        [Required]
        [StringLength(45)]
        public string Nombre_Actividad { get; set; }

        [Required]
        [StringLength(45)]
        public string Descripcion_Actividad { get; set; }

        [Required]
        public int Tiempo_Caducidad { get; set; }

        [Required]
        public int Evalua_Cantidad { get; set; }

        [Required]
        public int Evalua_Usuario { get; set; }

        [Required]
        public int Evalua_Politica { get; set; }

        public int? Ienti_Grafica_Actividad { get; set; }

        public int? Ienti_Grafica_Actividad_mindfuncion { get; set; }

        [Required]
        public int actividad_final { get; set; }

        [Required]
        public int estado_envio_correo { get; set; }
    }

}
