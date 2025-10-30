namespace ComicStore.Web.Models
{
    public class ComicFiltersVM
    {
        public string? Titulo { get; set; }
        public int? IdSerie { get; set; }
        public int? IdEditorial { get; set; }
        public int? Anio { get; set; }
        public decimal? PrecioMin { get; set; }
        public decimal? PrecioMax { get; set; }
        public bool SoloConStock { get; set; }

        public List<SerieModel> Series { get; set; } = new();
        public List<EditorialModel> Editoriales { get; set; } = new();

        public List<ComicModel> Resultados { get; set; } = new();
    }
}