using System.ComponentModel.DataAnnotations;

namespace WebAppSosteniaPlus.Models
{
    public enum TipoTFT { TFG, TFM, Tesis }

    public class TFT
    {
        [Key]
        public int TFTId { get; set; }

        [Required, StringLength(250)]
        [Display(Name = "Título")]
        public string Titulo { get; set; }

        [Required]
        [Display(Name = "Tipo")]
        public TipoTFT Tipo { get; set; }

        [Required, StringLength(250)]
        [Display(Name = "Autor y director/es")]
        public string AutorDirectores { get; set; }

        [Required, Range(1990, 2100)]
        [Display(Name = "Año")]
        public int Anio { get; set; }

        [Required, StringLength(2000), DataType(DataType.MultilineText)]
        public string Resumen { get; set; }

        [StringLength(250)]
        [Display(Name = "Palabras clave")]
        public string PalabrasClave { get; set; }

        [Url, StringLength(500)]
        [Display(Name = "URL del PDF (UPM)")]
        public string Url { get; set; }

        public string UserId { get; set; }

        public virtual ApplicationUser User { get; set; }
    }
}