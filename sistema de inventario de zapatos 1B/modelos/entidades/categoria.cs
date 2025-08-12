using modelos.conexion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace modelos.entidades
{
    public class categoria
    {
        private int IDcategoria;
        private string nombre;

        public int IDcategoria1 { get => IDcategoria; set => IDcategoria = value; }
        public string Nombre { get => nombre; set => nombre = value; }

        public static DataTable cargarCategoria()
        {
            SqlConnection sqlConnection = conexionDB.conectar();
            string consultaQuery = "select Id, Nombre from Categorias";
            SqlDataAdapter add = new SqlDataAdapter(consultaQuery, sqlConnection);
            DataTable tablaCarga = new DataTable();
            add.Fill(tablaCarga);
            return tablaCarga;

        }

    }
}
