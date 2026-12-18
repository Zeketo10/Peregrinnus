using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace KioscoRecreoFinal
{
    public partial class PROVEEDORESview : UserControl
    {
        private ConexionBD conexion = new ConexionBD();
        public PROVEEDORESview()
        {
            InitializeComponent();
            CargarProveedores();
            textBox1.TextChanged += textBox1_TextChanged;
            dataGridView1.CellEndEdit += dataGridView1_CellEndEdit;
        }

        private void CargarProveedores()
        {
            try
            {
                string query = "SELECT id_proveedor, nombre, contacto, cuil, fecha_creacion FROM proveedores ORDER BY id_proveedor DESC";
                DataTable tabla = conexion.EjecutarConsulta(query);
                dataGridView1.DataSource = tabla;
                dataGridView1.Columns["id_proveedor"].HeaderText = "ID";
                dataGridView1.Columns["nombre"].HeaderText = "Nombre";
                dataGridView1.Columns["contacto"].HeaderText = "Contacto";
                dataGridView1.Columns["cuil"].HeaderText = "CUIL";
                dataGridView1.Columns["fecha_creacion"].HeaderText = "Fecha Creacion";
                if (dataGridView1.Columns.Contains("id_proveedor")) dataGridView1.Columns["id_proveedor"].ReadOnly = true;
                if (dataGridView1.Columns.Contains("fecha_creacion")) dataGridView1.Columns["fecha_creacion"].ReadOnly = true;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                foreach (DataGridViewColumn col in dataGridView1.Columns)
                {
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    col.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar proveedores: " + ex.Message);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string filtro = textBox1.Text.Trim().Replace("'", "''");
                string query = "SELECT id_proveedor, nombre, contacto, cuil, fecha_creacion FROM proveedores WHERE nombre LIKE '%" + filtro + "%' OR contacto LIKE '%" + filtro + "%' OR cuil LIKE '%" + filtro + "%' ORDER BY id_proveedor DESC";
                DataTable tabla = conexion.EjecutarConsulta(query);
                dataGridView1.DataSource = tabla;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                if (dataGridView1.Columns.Contains("id_proveedor")) dataGridView1.Columns["id_proveedor"].ReadOnly = true;
                if (dataGridView1.Columns.Contains("fecha_creacion")) dataGridView1.Columns["fecha_creacion"].ReadOnly = true;
                dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                foreach (DataGridViewColumn col in dataGridView1.Columns)
                {
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    col.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
            }
            catch (Exception)
            {
            }
        }

        private void btnAñadir_Click(object sender, EventArgs e)
        {
            AgregarProveedorForm form = new AgregarProveedorForm();
            form.Owner = this.FindForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                CargarProveedores();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id_proveedor"].Value);
            DialogResult result = MessageBox.Show("¿Eliminar proveedor seleccionado?", "Eliminar", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                try
                {
                    conexion.EjecutarComando("DELETE FROM proveedores WHERE id_proveedor = " + id);
                    CargarProveedores();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            }
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id_proveedor"].Value);
                string col = dataGridView1.Columns[e.ColumnIndex].Name;
                string valor = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString() ?? "";

                if (col == "nombre")
                {
                    using (MySqlConnection conn = conexion.ObtenerConexion())
                    {
                        conn.Open();
                        MySqlCommand cmd = new MySqlCommand("UPDATE proveedores SET nombre=@v, fecha_modificacion=CURDATE() WHERE id_proveedor=@id", conn);
                        cmd.Parameters.AddWithValue("@v", valor);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                else if (col == "contacto")
                {
                    using (MySqlConnection conn = conexion.ObtenerConexion())
                    {
                        conn.Open();
                        MySqlCommand cmd = new MySqlCommand("UPDATE proveedores SET contacto=@v, fecha_modificacion=CURDATE() WHERE id_proveedor=@id", conn);
                        cmd.Parameters.AddWithValue("@v", string.IsNullOrEmpty(valor) ? null : valor);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                else if (col == "cuil")
                {
                    using (MySqlConnection conn = conexion.ObtenerConexion())
                    {
                        conn.Open();
                        MySqlCommand cmd = new MySqlCommand("UPDATE proveedores SET cuil=@v, fecha_modificacion=CURDATE() WHERE id_proveedor=@id", conn);
                        cmd.Parameters.AddWithValue("@v", string.IsNullOrEmpty(valor) ? null : valor);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
                CargarProveedores();
            }
        }
    }
}
