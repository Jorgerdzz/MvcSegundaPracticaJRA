using Microsoft.Data.SqlClient;
using MvcSegundaPracticaJRA.Models;
using System.Data;

namespace MvcSegundaPracticaJRA.Repositories
{
    public class RepositoryComic
    {
        private DataTable tablaComics;
        private SqlConnection cn;
        private SqlCommand com;

        public RepositoryComic()
        {
            string connectionString = "Data Source=LOCALHOST\\DEVELOPER;Initial Catalog=COMICS;User ID=SA;Trust Server Certificate=True";
            string sql = "select * from COMICS";
            SqlDataAdapter ad = new SqlDataAdapter(sql, connectionString);
            this.tablaComics = new DataTable();
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
            ad.Fill(this.tablaComics);
        }

        public List<Comic> GetComics()
        {
            var consulta = from datos in this.tablaComics.AsEnumerable()
                           select datos;
            List<Comic> comics = new List<Comic>();
            foreach(var row in consulta)
            {
                Comic c = new Comic
                {
                    IdComic = row.Field<int>("IDCOMIC"),
                    Nombre = row.Field<string>("NOMBRE"),
                    Imagen = row.Field<string>("IMAGEN"),
                    Descripcion = row.Field<string>("DESCRIPCION"),
                };
                comics.Add(c);
            }
            return comics;
        }

        public Comic FindComicById(int idComic)
        {
            var consulta = from datos in this.tablaComics.AsEnumerable()
                           where datos.Field<int>("IDCOMIC") == idComic
                           select datos;
            var row = consulta.First();
            Comic c = new Comic
            {
                IdComic = row.Field<int>("IDCOMIC"),
                Nombre = row.Field<string>("NOMBRE"),
                Imagen = row.Field<string>("IMAGEN"),
                Descripcion = row.Field<string>("DESCRIPCION"),
            };
            return c;
        }

        public async Task CreateComic(string nombre, string imagen, string descripcion)
        {
            var consulta = from datos in this.tablaComics.AsEnumerable()
                           select datos;
            int idComic = consulta.Max(x => x.Field<int>("IDCOMIC"));
            idComic = idComic + 1;

            string sql = "insert into COMICS values(@idComic, @nombre, @imagen, @descripcion)";
            this.com.Parameters.AddWithValue("@idComic", idComic);
            this.com.Parameters.AddWithValue("@nombre", nombre);
            this.com.Parameters.AddWithValue("@imagen", imagen);
            this.com.Parameters.AddWithValue("@descripcion", descripcion);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();

        }

    }
}
