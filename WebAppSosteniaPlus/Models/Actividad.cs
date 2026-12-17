using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace WebAppSosteniaPlus.Models
{
    public enum TipoActividad
    {
        Carrera,
        Hackaton,
        Fiesta,
        Feria,
        Foro,
        Otro
    }

    public class Actividad
    {
        [Key]
        public int ActividadID { get; set; }

        [Required]
        public string Titulo { get; set; }

        [Required]
        public TipoActividad Tipo { get; set; }

        public string Proposito { get; set; }

        public string Destinatarios { get; set; }

        public string RequisitosAsistencia { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "Fecha")] 
        public DateTime Fecha { get; set; }

        [Url]
        public string Url { get; set; }

        public String UserId { get; set; }

        public virtual ApplicationUser User { get; set; }
    }
}