using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Windows.Forms;
namespace modelos.conexion
{
    public class conexionDB
    {
        private static string servidor = "Roberth";
        private static string database = "ZapatosDB";   

        public static SqlConnection conectar()
        {
            try
            {
                string cadena = $"Data source = {servidor}; Initial Catalog = {database}; Integrated Security = true;";
                SqlConnection sqlConnection = new SqlConnection(cadena);
                sqlConnection.Open();
                return sqlConnection;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("NO SE pudo conectar al servidor"+ex, "error de conexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
    }
}
