using System.ComponentModel.DataAnnotations;

namespace ComicStore.Web.Models
{
    public class SerieModel
    {
        public int IdSerie { get; set; }
        [Required, StringLength(100)]
        public string Nombre { get; set; } = "";
        public string? Descripcion { get; set; }
    }
}