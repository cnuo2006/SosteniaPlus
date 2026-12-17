using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace WebAppSosteniaPlus.Models
{
    public class Noticia
    {
        [Key]
        public int NoticiaId { get; set; }

        [Required]
        public string Titulo { get; set; }
        [Required]

        public string Texto { get; set; }
        [Required]

        public string Autor { get; set; }

        public string PalabrasClave { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "Fecha")]
        public DateTime? Fecha { get; set; }

        public string UserId { get; set; }

        public virtual ApplicationUser User { get; set; }
    }
}