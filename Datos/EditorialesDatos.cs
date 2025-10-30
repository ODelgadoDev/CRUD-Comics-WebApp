using ComicStore.Web.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ComicStore.Web.Datos
{
    public class EditorialesDatos
    {
        private readonly Conexion _cn;
        public EditorialesDatos(IConfiguration config) { _cn = new Conexion(config); }

        public List<EditorialModel> Listar()
        {
            var lista = new List<EditorialModel>();
            using var con = new SqlConnection(_cn.GetCadenaSQL());
            con.Open();

            using var cmd = new SqlCommand("SP_EDITORIAL_LISTAR", con);
            cmd.CommandType = CommandType.StoredProcedure;

            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new EditorialModel
                {
                    IdEditorial = Convert.ToInt32(dr["ID_EDITORIAL"]),
                    Nombre = dr["NOMBRE"].ToString()!,
                    Pais = dr["PAIS"] as string
                });
            }
            return lista;
        }
    }
}