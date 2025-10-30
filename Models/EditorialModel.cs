using System.ComponentModel.DataAnnotations;

namespace ComicStore.Web.Models
{
    public class EditorialModel
    {
        public int IdEditorial { get; set; }
        [Required, StringLength(100)]
        public string Nombre { get; set; } = "";
        public string? Pais { get; set; }
    }
}