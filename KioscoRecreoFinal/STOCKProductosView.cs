using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace KioscoRecreoFinal
{
    public partial class STOCKProductosView : UserControl
    {
        private ConexionBD conexion = new ConexionBD();
        public STOCKProductosView()
        {
            InitializeComponent();
            CargarStock();
            textBox1.TextChanged += textBox1_TextChanged;
            dataGridView1.CellEndEdit += dataGridView1_CellEndEdit;
            dataGridView1.KeyPress += dataGridView1_KeyPress;
        }

        private void CargarStock()
        {
            try
            {
                string query = "SELECT id_stock, codigo_barras, nombre, cantidad, precio, categoria, fecha_creacion FROM stock ORDER BY id_stock DESC";
                DataTable tabla = conexion.EjecutarConsulta(query);
                dataGridView1.DataSource = tabla;
                dataGridView1.Columns["id_stock"].HeaderText = "ID";
                dataGridView1.Columns["codigo_barras"].HeaderText = "Codigo de Barra";
                dataGridView1.Columns["nombre"].HeaderText = "Nombre";
                dataGridView1.Columns["cantidad"].HeaderText = "Stock/Cantidad";
                dataGridView1.Columns["precio"].HeaderText = "Precio";
                dataGridView1.Columns["categoria"].HeaderText = "Categoria";
                dataGridView1.Columns["fecha_creacion"].HeaderText = "Fecha Creacion";
                if (dataGridView1.Columns.Contains("id_stock")) dataGridView1.Columns["id_stock"].ReadOnly = true;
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
                MessageBox.Show("Error al cargar stock: " + ex.Message);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string filtro = textBox1.Text.Trim().Replace("'", "''");
                string query = "SELECT id_stock, codigo_barras, nombre, cantidad, precio, categoria, fecha_creacion FROM stock WHERE nombre LIKE '%" + filtro + "%' OR codigo_barras LIKE '%" + filtro + "%' OR categoria LIKE '%" + filtro + "%' ORDER BY id_stock DESC";
                DataTable tabla = conexion.EjecutarConsulta(query);
                dataGridView1.DataSource = tabla;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                if (dataGridView1.Columns.Contains("id_stock")) dataGridView1.Columns["id_stock"].ReadOnly = true;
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
            AgregarProductoForm form = new AgregarProductoForm();
            form.Owner = this.FindForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                CargarStock();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id_stock"].Value);
            DialogResult result = MessageBox.Show("¿Eliminar producto seleccionado?", "Eliminar", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                try
                {
                    conexion.EjecutarComando("DELETE FROM stock WHERE id_stock = " + id);
                    CargarStock();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            }
        }

        private void dataGridView1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (dataGridView1.CurrentCell == null) return;
            string col = dataGridView1.Columns[dataGridView1.CurrentCell.ColumnIndex].Name;
            if (col == "codigo_barras" || col == "cantidad" || col == "id_stock")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
            if (col == "precio")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                {
                    e.Handled = true;
                }
            }
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id_stock"].Value);
                string col = dataGridView1.Columns[e.ColumnIndex].Name;
                string valor = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString() ?? "";

                if (col == "codigo_barras")
                {
                    using (MySqlConnection conn = conexion.ObtenerConexion())
                    {
                        conn.Open();
                        MySqlCommand cmd = new MySqlCommand("UPDATE stock SET codigo_barras=@v, fecha_modificacion=CURDATE() WHERE id_stock=@id", conn);
                        cmd.Parameters.AddWithValue("@v", string.IsNullOrEmpty(valor) ? null : valor);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                else if (col == "nombre")
                {
                    using (MySqlConnection conn = conexion.ObtenerConexion())
                    {
                        conn.Open();
                        MySqlCommand cmd = new MySqlCommand("UPDATE stock SET nombre=@v, fecha_modificacion=CURDATE() WHERE id_stock=@id", conn);
                        cmd.Parameters.AddWithValue("@v", valor);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                else if (col == "cantidad")
                {
                    int cant = 0;
                    int.TryParse(valor, out cant);
                    using (MySqlConnection conn = conexion.ObtenerConexion())
                    {
                        conn.Open();
                        MySqlCommand cmd = new MySqlCommand("UPDATE stock SET cantidad=@v, fecha_modificacion=CURDATE() WHERE id_stock=@id", conn);
                        cmd.Parameters.AddWithValue("@v", cant);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                else if (col == "precio")
                {
                    decimal prec = 0;
                    decimal.TryParse(valor.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out prec);
                    using (MySqlConnection conn = conexion.ObtenerConexion())
                    {
                        conn.Open();
                        MySqlCommand cmd = new MySqlCommand("UPDATE stock SET precio=@v, fecha_modificacion=CURDATE() WHERE id_stock=@id", conn);
                        cmd.Parameters.AddWithValue("@v", prec);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                else if (col == "categoria")
                {
                    using (MySqlConnection conn = conexion.ObtenerConexion())
                    {
                        conn.Open();
                        MySqlCommand cmd = new MySqlCommand("UPDATE stock SET categoria=@v, fecha_modificacion=CURDATE() WHERE id_stock=@id", conn);
                        cmd.Parameters.AddWithValue("@v", string.IsNullOrEmpty(valor) ? null : valor);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
                CargarStock();
            }
        }
    }
}
