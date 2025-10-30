using Microsoft.Data.SqlClient;

namespace ComicStore.Web.Datos
{
    public class Conexion
    {
        private readonly IConfiguration _config;
        public Conexion(IConfiguration config) { _config = config; }
        public string GetCadenaSQL() => _config.GetConnectionString("CadenaSQL")!;
    }
}