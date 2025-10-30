using ComicStore.Web.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ComicStore.Web.Datos
{
    public class SeriesDatos
    {
        private readonly Conexion _cn;
        public SeriesDatos(IConfiguration config) { _cn = new Conexion(config); }

        public List<SerieModel> Listar()
        {
            var lista = new List<SerieModel>();
            using var con = new SqlConnection(_cn.GetCadenaSQL());
            con.Open();

            using var cmd = new SqlCommand("SP_SERIE_LISTAR", con);
            cmd.CommandType = CommandType.StoredProcedure;

            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new SerieModel
                {
                    IdSerie = Convert.ToInt32(dr["ID_SERIE"]),
                    Nombre = dr["NOMBRE"].ToString()!,
                    Descripcion = dr["DESCRIPCION"] as string
                });
            }
            return lista;
        }
    }
}