using System;
using Punto;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;

namespace Punto.Forms
{
    public partial class frmProductos : Form
    {
        int idProducto = 0;
        public frmProductos()
        {
            InitializeComponent();
        }
        private void MostrarProducto()
        {

            try
            {
                Coneccion cn = new Coneccion();
                MySqlConnection conn = cn.ObtenerConexion();
               
                string query = "SELECT * FROM productos";
                MySqlDataAdapter da =new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvProductos.DataSource = dt;
                conn.Close();

            }
            catch(Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message);
            }
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int fila = e.RowIndex;
            if (fila >= 0)
            {
                idProducto = Convert.ToInt32(dgvProductos.Rows[fila].Cells["producto_id"].Value);
                txtCodigo.Text = dgvProductos.Rows[fila].Cells["codigo"].Value.ToString();
                txtNombre.Text = dgvProductos.Rows[fila].Cells["descripcion"].Value.ToString();
                txtPrecio.Text = dgvProductos.Rows[fila].Cells["precio"].Value.ToString();
                txtStock.Text = dgvProductos.Rows[fila].Cells["stock"].Value.ToString();
            }
        }

        private void frmProductos_Load(object sender, System.EventArgs e)
        {
            MostrarProducto();
        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            try
            {
                Coneccion cn = new Coneccion();
                MySqlConnection conn = cn.ObtenerConexion();

                string query = "INSERT INTO productos (codigo, descripcion, precio, stock) VALUES (@codigo, @descripcion, @precio, @stock)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                cmd.Parameters.AddWithValue("@descripcion", txtNombre.Text);
                cmd.Parameters.AddWithValue("@precio", txtPrecio.Text);
                cmd.Parameters.AddWithValue("@stock", txtStock.Text);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show(" El producto fue agregado");

                MostrarProducto();
            }
            catch(Exception ex)
            {
                MessageBox.Show("error" + ex.Message);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                Coneccion cn = new Coneccion();
                MySqlConnection conn = cn.ObtenerConexion();

                string query = @"UPDATE productos SET codigo = @codigo,descripcion = @descripcion, precio = @precio, stock = @stock WHERE producto_id = @id";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                cmd.Parameters.AddWithValue("@descripcion", txtNombre.Text);
                cmd.Parameters.AddWithValue("@precio", txtPrecio.Text);
                cmd.Parameters.AddWithValue("@stock", txtStock.Text);
                cmd.Parameters.AddWithValue("@id", idProducto);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Producto actualizado correctamente");

                MostrarProducto();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idProducto == 0)
                {
                    MessageBox.Show("Primero sewleccione un producto que dese borrar");
                    return;
                }
                DialogResult resultado = MessageBox.Show("Esta seguro de  eliminar este producto?","Confirme la elecion por favor", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (resultado == DialogResult.Yes)
                {
                    Coneccion cn = new Coneccion();
                    MySqlConnection conn = cn.ObtenerConexion();
                    string query = "DELETE FROM productos WHERE producto_id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", idProducto);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    MessageBox.Show("el producto a sido eliminado");
                    MostrarProducto();
                }


            }
            catch(Exception ex)
            {
                MessageBox.Show("ubo un problema al eliminar" + ex.Message);
            }
        }
    }
}
