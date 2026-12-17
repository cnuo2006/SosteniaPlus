using System;
using System.ComponentModel.DataAnnotations;

namespace WebAppSosteniaPlus.Models
{
    public class Video
    {
        [Key]
        [Display(Name = "Identificador")]
        public int VideoId { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [Display(Name = "Título")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "El autor o autores son obligatorios.")]
        [Display(Name = "Autor/es")]
        public string Autores { get; set; }

        [Required(ErrorMessage = "Las palabras clave son obligatorias.")]
        [Display(Name = "Palabras clave")]
        public string PalabrasClave { get; set; }

        [Required(ErrorMessage = "El resumen es obligatorio.")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Resumen")]
        public string Resumen { get; set; }

        [Required(ErrorMessage = "La duración es obligatoria.")]
        [Range(1, 10000, ErrorMessage = "La duración debe ser un número mayor que 0 y menor que 10000(en minutos).")]
        [Display(Name = "Duración (min)")]
        public int Duracion { get; set; }

        [Required(ErrorMessage = "La URL del vídeo es obligatoria.")]
        [Url(ErrorMessage = "Introduce una URL válida (por ejemplo, https://...).")]
        [Display(Name = "URL")]
        public string Url { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "Fecha")]
        public DateTime Fecha { get; set; }

        public string UserId { get; set; }

        public virtual ApplicationUser User { get; set; }
    }
}