using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Radicacion.PlantillaValidacion
{
    [Table("relacion_script_plantilla")]
    public class RelacionScriptPlantilla
    {
        // 🔹 Llave compuesta (EF Core requiere configuración fluida si se usa EF)
        [Key]
        [Column(Order = 1)]
        public int script_actividades_Id_Script { get; set; }

        [Key]
        [Column(Order = 2)]
        public int Plantilla_Validacion_Id_Plantilla_Validacion { get; set; }

        [StringLength(120)]
        public string Campo_busqueda_plantilla { get; set; }
    }
}

