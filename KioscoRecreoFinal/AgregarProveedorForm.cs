using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace KioscoRecreoFinal
{
    public partial class AgregarProveedorForm : Form
    {
        private ConexionBD conexion = new ConexionBD();
        public AgregarProveedorForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string cuil = txtCUIL.Text.Trim();
            string contacto = txtContacto.Text.Trim();

            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("El nombre es obligatorio");
                return;
            }

            try
            {
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();
                    string query = "INSERT INTO proveedores (nombre, contacto, cuil) VALUES (@nombre, @contacto, @cuil)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@contacto", string.IsNullOrEmpty(contacto) ? null : contacto);
                    cmd.Parameters.AddWithValue("@cuil", string.IsNullOrEmpty(cuil) ? null : cuil);
                    cmd.ExecuteNonQuery();

                    string queryHistorial = "INSERT INTO historial (tipo, descripcion, fecha, hora, nombre_producto, cantidad_cambio) VALUES ('PROVEEDOR', @descripcion, CURDATE(), CURTIME(), @nombre_producto, 0)";
                    MySqlCommand cmdHist = new MySqlCommand(queryHistorial, conn);
                    cmdHist.Parameters.AddWithValue("@descripcion", $"Se añadio el proveedor '{nombre}'");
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
