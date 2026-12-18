using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace KioscoRecreoFinal
{
    public partial class AgregarProductoForm : Form
    {
        private ConexionBD conexion = new ConexionBD();
        public AgregarProductoForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string codigoBarras = txtCodigoBarras.Text.Trim();
            string categoria = txtCategoria.Text.Trim();
            string precioStr = txtPrecio.Text.Trim();
            string stockStr = txtStock.Text.Trim();

            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("El nombre es obligatorio");
                return;
            }

            decimal precio = 0;
            decimal.TryParse(precioStr, out precio);

            int stock = 0;
            if (!string.IsNullOrEmpty(stockStr))
            {
                int.TryParse(stockStr, out stock);
            }

            try
            {
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();
                    string query = "INSERT INTO stock (codigo_barras, nombre, cantidad, precio, categoria, fecha_creacion, fecha_modificacion) VALUES (@codigo_barras, @nombre, @cantidad, @precio, @categoria, CURDATE(), CURDATE())";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@codigo_barras", string.IsNullOrEmpty(codigoBarras) ? null : codigoBarras);
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@cantidad", stock);
                    cmd.Parameters.AddWithValue("@precio", precio);
                    cmd.Parameters.AddWithValue("@categoria", string.IsNullOrEmpty(categoria) ? null : categoria);
                    cmd.ExecuteNonQuery();

                    string queryHistorial = "INSERT INTO historial (tipo, descripcion, fecha, hora, nombre_producto, cantidad_cambio) VALUES ('STOCK', @descripcion, CURDATE(), CURTIME(), @nombre_producto, 0)";
                    MySqlCommand cmdHist = new MySqlCommand(queryHistorial, conn);
                    cmdHist.Parameters.AddWithValue("@descripcion", $"Se añadio el producto '{nombre}'");
                    cmdHist.Parameters.AddWithValue("@nombre_producto", nombre);
                    cmdHist.ExecuteNonQuery();
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
