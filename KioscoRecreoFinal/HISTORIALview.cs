using System;
using System.Data;
using System.Windows.Forms;

namespace KioscoRecreoFinal
{
    public partial class HISTORIALview : UserControl
    {
        private ConexionBD conexion = new ConexionBD();
        public HISTORIALview()
        {
            InitializeComponent();
            CargarHistorial();
            textBox1.TextChanged += textBox1_TextChanged;
        }

        private void CargarHistorial()
        {
            try
            {
                string query = "SELECT id_historial, tipo, descripcion, fecha, hora FROM historial WHERE tipo IS NOT NULL ORDER BY id_historial DESC";
                DataTable tabla = conexion.EjecutarConsulta(query);
                dataGridView1.DataSource = tabla;
                if (tabla.Columns.Contains("id_historial"))
                    dataGridView1.Columns["id_historial"].HeaderText = "ID";
                if (tabla.Columns.Contains("tipo"))
                    dataGridView1.Columns["tipo"].HeaderText = "Tipo";
                if (tabla.Columns.Contains("descripcion"))
                    dataGridView1.Columns["descripcion"].HeaderText = "Descripcion";
                if (tabla.Columns.Contains("fecha"))
                    dataGridView1.Columns["fecha"].HeaderText = "Fecha";
                if (tabla.Columns.Contains("hora"))
                    dataGridView1.Columns["hora"].HeaderText = "Hora";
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
                MessageBox.Show("Error al cargar historial: " + ex.Message);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string filtro = textBox1.Text.Trim().Replace("'", "''");
                string query = "SELECT id_historial, tipo, descripcion, fecha, hora FROM historial WHERE tipo IS NOT NULL AND (descripcion LIKE '%" + filtro + "%' OR fecha LIKE '%" + filtro + "%' OR tipo LIKE '%" + filtro + "%') ORDER BY id_historial DESC";
                DataTable tabla = conexion.EjecutarConsulta(query);
                dataGridView1.DataSource = tabla;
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
            catch (Exception)
            {
            }
        }
    }
}
