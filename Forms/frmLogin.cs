using MySql.Data.MySqlClient;
using System;
using System.Diagnostics.Eventing.Reader;
using System.Windows.Forms;

namespace Punto.Forms
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, System.EventArgs e)
        {
            string usuario = txtUser.Text.Trim();
            string contrasena = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(usuario)|| string .IsNullOrEmpty(contrasena))
            {
                MessageBox.Show("favor de llenar todos los campos  por favor", "campos vacios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Coneccion conClase = new Coneccion();
                MySqlConnection dbConn = conClase.ObtenerConexion();
                if (dbConn== null)
                {
                    MessageBox.Show("No se puede conectar a la base de datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
               
                string query = "SELECT * FROM usuarios WHERE username = @usuario AND password = @password";
                MySqlCommand cmd = new MySqlCommand(query, dbConn);
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@password",contrasena);

                MySqlDataReader reader = cmd.ExecuteReader();
               

                if(reader.Read())
                {
                    
                    MessageBox.Show("Acceso autorizado", "Correcto",MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dbConn.Close();

                    this.Hide();

                    frmPrincipal principal = new frmPrincipal();
                    principal.Show();
                }
                else
                {
                    MessageBox.Show("usuario o contraseña estan mal", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dbConn.Close();

                }

            }
            catch(Exception ex)
            {
                MessageBox.Show("Error: "+ ex.Message);

            }


          
        }
    }
}
