using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Punto
{
    internal class Coneccion
    {
        private readonly string cadena;
        public Coneccion()
        {
            cadena = "Server=localhost;Database=PuntoDB;Uid=root;Pwd=;Port=3306;SslMode=none;";
        }
        public MySqlConnection ObtenerConexion()
        {
            try
            {
                MySqlConnection conexion = new MySqlConnection(cadena);
                conexion.Open(); 
                return conexion;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexion: " + ex.Message);
                return null;
            }
           

        }

    }
}
