using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Modelos
{
    public class Conexion
    {
        private static string servidor = "LAB03-DS-EQ13\\SQLEXPRESS"; // Linea Cambiante
        private static string basededatos = "CRUD";

        public static SqlConnection conectar()
        {
            //Aqui para mejorarlo falta algo llamado trycatch
            string cadena = $"Data source={servidor};Initial Catalog={basededatos};Integrated Security = true;";
            SqlConnection conexion = new SqlConnection(cadena);
            conexion.Open();
            return conexion;

        }
    }
}
