using modelos.conexion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace modelos.entidades
{
    public class zapatos
    {
        private int idZapato;
        private int idCategoria;
        private string categoria;
        private string nombre;
        private double precio;
        private string imageURL;
        private DateTime fechaCreacion;

        public int IdZapato { get => idZapato; set => idZapato = value; }
        public int IdCategoria { get => idCategoria; set => idCategoria = value; }
        public string Nombre { get => nombre; set => nombre = value; }

        public string ImageURL { get => imageURL; set => imageURL = value; }
        public DateTime FechaCreacion { get => fechaCreacion; set => fechaCreacion = value; }
        public double Precio { get => precio; set => precio = value; }
        public string Categoria { get => categoria; set => categoria = value; }

        public static DataTable cargar_zapatos()
        {
            try
            {
                SqlConnection sqlConnection = conexionDB.conectar();
                string cadena = " select *from vistaCategoria;";
                SqlDataAdapter data = new SqlDataAdapter(cadena, sqlConnection);
                DataTable tabla = new DataTable();
                data.Fill(tabla);
                return tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show("error al cargar datos" + ex);
                return null;

                
            }
        }

        public bool insertar()
        {
            try
            {
                SqlConnection conexion = conexionDB.conectar();
                string cadena = " insert into Zapatos (CategoriaId, Nombre, Precio, ImagenURL, FechaCreacion) values (@categoria,@nombre,@precio,@imagen,@fecha);";
                SqlCommand insertar = new SqlCommand(cadena, conexion);
                insertar.Parameters.AddWithValue("@categoria", idCategoria);
                insertar.Parameters.AddWithValue("@nombre", nombre);
                insertar.Parameters.AddWithValue("@precio", precio);
                insertar.Parameters.AddWithValue("@imagen", imageURL);
                insertar.Parameters.AddWithValue("@fecha", fechaCreacion);
                insertar.ExecuteNonQuery();
                MessageBox.Show("excelente datos registrados", "datos", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return true;



            }
            catch (Exception ex)
            {
                MessageBox.Show("verifica si la consulta esta correcta"+ ex, "error al insertar datos", MessageBoxButtons.OK,MessageBoxIcon.Error);
                return false;
                
            }
        }

        public bool eliminarZapato(int id)
        {

            try
            {
                SqlConnection sqlConnection = conexionDB.conectar();
                string comando = "delete from zapatos where id=@id";
                SqlCommand delete = new SqlCommand(comando, sqlConnection);
                delete.Parameters.AddWithValue("@id", id);
                delete.ExecuteNonQuery();
                return true;

            }
            catch (Exception)
            {
                MessageBox.Show("Error al eliminar");
                return false;
            }

        }

        public bool actulizar()
        {
            SqlConnection sqlConnection = conexionDB.conectar();
            string comando = @"update Zapatos 
                            set Zapatos.Nombre = @nombre,
                            Precio = @precio,
                            ImagenURL = @imagen,
                            FechaCreacion = @fecha,
                            CategoriaId = (SELECT Id FROM Categorias WHERE nombre = @categoria)
                            WHERE Zapatos.Id = @idzapato";

            SqlCommand sqlCommand = new SqlCommand(comando, sqlConnection);
            sqlCommand.Parameters.AddWithValue("@nombre", nombre);
            sqlCommand.Parameters.AddWithValue("@precio", precio);
            sqlCommand.Parameters.AddWithValue("@imagen", imageURL ?? (object)DBNull.Value);
            sqlCommand.Parameters.AddWithValue("@fecha", fechaCreacion);
            sqlCommand.Parameters.AddWithValue("@categoria", categoria);
            sqlCommand.Parameters.AddWithValue("@idzapato", idZapato);
            if (sqlCommand.ExecuteNonQuery() > 0)
            {
                sqlCommand.Parameters.AddWithValue("@imagen", imageURL ?? (object)DBNull.Value);
                return true;
            }
            else
            {
                return false;
            }

        }

        public static DataTable buscar(string termino)
        {
            SqlConnection sqlConnection = conexionDB.conectar();
            string comando = $"select Zapatos.id, Zapatos.Nombre, Categorias.Nombre from " +
                $"Zapatos inner join Categorias on Categorias.id = Zapatos.CategoriaId " +
                $"where Zapatos.Nombre like '%{termino}%'; ";

            SqlCommand sql = new SqlCommand(comando, sqlConnection);

            SqlDataAdapter adapter = new SqlDataAdapter(sql);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);
            return tabla;

        }
    }
}
