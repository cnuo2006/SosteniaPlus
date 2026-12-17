using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace WebAppSosteniaPlus.Models
{

    public enum TipoRecursoHW
    {
        Sensor,
        Actuador,
        Mota,
        Generador,
        Bateria,
        EstacionMeteorologica,
        Camara,
        PlacaFotovoltaica,
        PuntoRecargaVehiculosElectricos,
        EstacionBicicletasPatinetes,
        Otro
    }
    public enum Ubicacion
    {
        Centro,
        Edificio,
        Planta,
        Aula,
        Despacho,
        Cafeteria,
        Biblioteca,
        Jardines,
        Otro
    }

    public class RecursosHW
    {
        [Key]
        public int RecursoHWID { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public TipoRecursoHW TipoRecurso { get; set; }

        public string Magnitudes { get; set; }

        public Ubicacion Ubicacion { get; set; }

        public string Fabricante { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "Fecha Adquisición")]
        public DateTime? FechaAdquisicion { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "Fecha Implantación")]
        public DateTime? FechaImplantacion { get; set; }

        public string ObjetivoImplantacion { get; set; }

        public string PalabrasClave { get; set; }

        public string UserId { get; set; }

        public virtual ApplicationUser User { get; set; }
    }
}