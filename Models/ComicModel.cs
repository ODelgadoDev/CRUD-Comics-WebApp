using System.ComponentModel.DataAnnotations;

namespace ComicStore.Web.Models
{
    public class ComicModel
    {
        public int IdComic { get; set; }

        [Required, StringLength(150)]
        public string Titulo { get; set; } = "";

        [Required] public int IdSerie { get; set; }
        [Range(0, 9999)] public int Numero { get; set; }
        [Range(1930, 2100)] public int Anio { get; set; }
        [Range(0, 999999)] public decimal Precio { get; set; }
        [Range(0, 99999)] public int Stock { get; set; }
        [Required] public int IdEditorial { get; set; }

        public string? PortadaUrl { get; set; }
        public string? Sinopsis { get; set; }

        // Para mostrar en Listar (joins)
        public string? Serie { get; set; }
        public string? Editorial { get; set; }
    }
}