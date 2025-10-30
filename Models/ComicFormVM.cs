namespace ComicStore.Web.Models
{
    public class ComicFormVM
    {
        public ComicModel Comic { get; set; } = new();
        public List<SerieModel> Series { get; set; } = new();
        public List<EditorialModel> Editoriales { get; set; } = new();
    }
}