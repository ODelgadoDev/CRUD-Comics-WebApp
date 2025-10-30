using ComicStore.Web.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ComicStore.Web.Datos
{
    public class ComicsDatos
    {
        private readonly Conexion _cn;
        public ComicsDatos(IConfiguration config) { _cn = new Conexion(config); }

        public List<ComicModel> Listar(ComicFiltersVM f)
        {
            var lista = new List<ComicModel>();
            using var con = new SqlConnection(_cn.GetCadenaSQL());
            con.Open();

            using var cmd = new SqlCommand("SP_COMIC_LISTAR", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TITULO",         (object?)f.Titulo      ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ID_SERIE",       (object?)f.IdSerie      ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ID_EDITORIAL",   (object?)f.IdEditorial  ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ANIO",           (object?)f.Anio         ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PRECIO_MIN",     (object?)f.PrecioMin    ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PRECIO_MAX",     (object?)f.PrecioMax    ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SOLO_CON_STOCK", f.SoloConStock ? 1 : (object)DBNull.Value);
            // Si no usas paginación:
            cmd.Parameters.AddWithValue("@PAGE", DBNull.Value);
            cmd.Parameters.AddWithValue("@PAGESIZE", DBNull.Value);

            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new ComicModel
                {
                    IdComic     = Convert.ToInt32(dr["ID_COMIC"]),
                    Titulo      = dr["TITULO"].ToString()!,
                    IdSerie     = dr["ID_SERIE"] == DBNull.Value ? 0 : Convert.ToInt32(dr["ID_SERIE"]),
                    Serie       = dr["SERIE"]?.ToString(),
                    IdEditorial = dr["ID_EDITORIAL"] == DBNull.Value ? 0 : Convert.ToInt32(dr["ID_EDITORIAL"]),
                    Editorial   = dr["EDITORIAL"]?.ToString(),
                    Numero      = dr["NUMERO"] == DBNull.Value ? 0 : Convert.ToInt32(dr["NUMERO"]),
                    Anio        = dr["ANIO"] == DBNull.Value ? 0 : Convert.ToInt32(dr["ANIO"]),
                    Precio      = dr["PRECIO"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["PRECIO"]),
                    Stock       = dr["STOCK"]  == DBNull.Value ? 0 : Convert.ToInt32(dr["STOCK"]),

                    // 🔽 NUEVO: mapeo para que la portada y sinopsis lleguen a la vista Listar
                    PortadaUrl  = dr["PORTADA_URL"] == DBNull.Value ? null : dr["PORTADA_URL"].ToString(),
                    Sinopsis    = dr["SINOPSIS"]    == DBNull.Value ? null : dr["SINOPSIS"].ToString()
                });
            }
            return lista;
        }

        public ComicModel? Obtener(int id)
        {
            ComicModel? c = null;
            using var con = new SqlConnection(_cn.GetCadenaSQL());
            con.Open();

            using var cmd = new SqlCommand("SP_COMIC_OBTENER", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_COMIC", id);

            using var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                c = new ComicModel
                {
                    IdComic     = Convert.ToInt32(dr["ID_COMIC"]),
                    Titulo      = dr["TITULO"].ToString()!,
                    IdSerie     = Convert.ToInt32(dr["ID_SERIE"]),
                    Numero      = Convert.ToInt32(dr["NUMERO"]),
                    Anio        = Convert.ToInt32(dr["ANIO"]),
                    Precio      = Convert.ToDecimal(dr["PRECIO"]),
                    Stock       = Convert.ToInt32(dr["STOCK"]),
                    IdEditorial = Convert.ToInt32(dr["ID_EDITORIAL"]),
                    PortadaUrl  = dr["PORTADA_URL"] as string,
                    Sinopsis    = dr["SINOPSIS"] as string
                };
            }
            return c;
        }

        public bool Guardar(ComicModel c)
        {
            using var con = new SqlConnection(_cn.GetCadenaSQL());
            con.Open();

            using var cmd = new SqlCommand("SP_COMIC_GUARDAR", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TITULO", c.Titulo);
            cmd.Parameters.AddWithValue("@ID_SERIE", c.IdSerie);
            cmd.Parameters.AddWithValue("@NUMERO", c.Numero);
            cmd.Parameters.AddWithValue("@ANIO", c.Anio);
            cmd.Parameters.AddWithValue("@PRECIO", c.Precio);
            cmd.Parameters.AddWithValue("@STOCK", c.Stock);
            cmd.Parameters.AddWithValue("@ID_EDITORIAL", c.IdEditorial);
            cmd.Parameters.AddWithValue("@PORTADA_URL", (object?)c.PortadaUrl ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SINOPSIS",    (object?)c.Sinopsis   ?? DBNull.Value);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Editar(ComicModel c)
        {
            using var con = new SqlConnection(_cn.GetCadenaSQL());
            con.Open();

            using var cmd = new SqlCommand("SP_COMIC_EDITAR", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ID_COMIC", c.IdComic);
            cmd.Parameters.AddWithValue("@TITULO", c.Titulo);
            cmd.Parameters.AddWithValue("@ID_SERIE", c.IdSerie);
            cmd.Parameters.AddWithValue("@NUMERO", c.Numero);
            cmd.Parameters.AddWithValue("@ANIO", c.Anio);
            cmd.Parameters.AddWithValue("@PRECIO", c.Precio);
            cmd.Parameters.AddWithValue("@STOCK", c.Stock);
            cmd.Parameters.AddWithValue("@ID_EDITORIAL", c.IdEditorial);
            cmd.Parameters.AddWithValue("@PORTADA_URL", (object?)c.PortadaUrl ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SINOPSIS",    (object?)c.Sinopsis   ?? DBNull.Value);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int id)
        {
            using var con = new SqlConnection(_cn.GetCadenaSQL());
            con.Open();

            using var cmd = new SqlCommand("SP_COMIC_ELIMINAR", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_COMIC", id);

            return cmd.ExecuteNonQuery() > 0;
        }
    }
}