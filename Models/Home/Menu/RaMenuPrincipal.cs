using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Home.Menu
{
    
    [Table("ra_menu_principal")]
    public class RaMenuPrincipal
    {
        [Key]
        public int IdMenuPrincipal { get; set; }

        [Required]
        [StringLength(70)]
        public string NombreModulo { get; set; } = string.Empty;

        [Required]
        [StringLength(70)]
        public string ValueNode { get; set; } = string.Empty;

        [Required]
        public string ToltipNode { get; set; } = string.Empty;

        [Required]
        [StringLength(300)]
        public string UrlNode { get; set; } = string.Empty;

        [Required]
        [StringLength(60)]
        public string PageName { get; set; } = string.Empty;

        [Required]
        public int VisibleNode { get; set; }

        [Required]
        [StringLength(60)]
        public string NodoPlantillaRadicado { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string TipoPlantilla { get; set; } = string.Empty;

        [Required]
        public int IdPlantilla { get; set; }

        [Required]
        public string UrlExterna { get; set; } = string.Empty;

        [Required]
        public string UrlContent { get; set; } = string.Empty;

        [Required]
        [StringLength(40)]
        public string ValueContent { get; set; } = string.Empty;

        [Required]
        [StringLength(60)]
        public string ValueCard { get; set; } = string.Empty;

        [Required]
        [StringLength(120)]
        public string ValueCardConten { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string TIpoModulo { get; set; } = string.Empty;

        [Required]
        public int AcesoDirecto { get; set; }

        public int? IdPadre { get; set; }

        [Required]
        public int Orden { get; set; }

        [Required]
        [StringLength(120)]
        public string Icono { get; set; } = string.Empty;
    }

}
