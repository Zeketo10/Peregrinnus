using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace KioscoRecreoFinal
{
    public class ConexionBD
    {
        private string cadenaConexion = "Server=localhost;Port=3306;Database=kiosco_recreo;Uid=root;Pwd=;";

        public MySqlConnection ObtenerConexion()
        {
            MySqlConnection conexion = new MySqlConnection(cadenaConexion);
            return conexion;
        }

        public DataTable EjecutarConsulta(string consulta)
        {
            DataTable tabla = new DataTable();
            using (MySqlConnection conexion = ObtenerConexion())
            {
                conexion.Open();
                MySqlDataAdapter adaptador = new MySqlDataAdapter(consulta, conexion);
                adaptador.Fill(tabla);
            }
            return tabla;
        }

        public int EjecutarComando(string consulta)
        {
            int filasAfectadas = 0;
            using (MySqlConnection conexion = ObtenerConexion())
            {
                conexion.Open();
                MySqlCommand comando = new MySqlCommand(consulta, conexion);
                filasAfectadas = comando.ExecuteNonQuery();
            }
            return filasAfectadas;
        }
    }
}
