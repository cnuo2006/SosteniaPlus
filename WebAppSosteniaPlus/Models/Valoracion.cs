using System.ComponentModel.DataAnnotations;

namespace WebAppSosteniaPlus.Models
{
    public enum TipoRecurso
    {
        RecursoHW,
        DemostradorAnalizadorSW,
        TFT,
        Actividad,
        Video,
        Noticia
    }

    public class Valoracion
    {
        [Key]
        public int ValoracionID { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(200)]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "Debes seleccionar una puntuación.")]
        [Range(1, 5)]
        public int Voto { get; set; }

        [StringLength(300)]
        public string Descripcion { get; set; }

        [Required]
        public int RecursoID { get; set; }

        [Required]
        public TipoRecurso TipoRecurso { get; set; }

        public string UserId { get; set; }
    }
}