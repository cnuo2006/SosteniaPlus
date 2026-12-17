using System.ComponentModel.DataAnnotations;

namespace WebAppSosteniaPlus.Models
{
    public enum TipoDemostradorAnalizador { Demostrador, Analizador }

    public class DemostradorAnalizadorSW
    {
        [Key]
        public int DemostradorAnalizadorSWId { get; set; }

        [Required, StringLength(150)]
        public string Nombre { get; set; }

        [Required]
        [Display(Name = "Tipo de recurso")]
        public TipoDemostradorAnalizador Tipo { get; set; }

        [Required, StringLength(2000), DataType(DataType.MultilineText)]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Required, StringLength(500)]
        public string Objetivo { get; set; }

        [Required, StringLength(250)]
        [Display(Name = "Tecnologías utilizadas")]
        public string Tecnologias { get; set; }

        [StringLength(250)]
        [Display(Name = "Recursos HW asociados")]
        public string RecursosHWAsociados { get; set; }

        [StringLength(2000), DataType(DataType.MultilineText)]
        [Display(Name = "Resultados obtenidos")]
        public string Resultados { get; set; }

        [StringLength(250)]
        [Display(Name = "Palabras clave")]
        public string PalabrasClave { get; set; }

        public string UserId { get; set; }

        public virtual ApplicationUser User { get; set; }
    }
}