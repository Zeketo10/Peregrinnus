using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KioscoRecreoFinal
{
    public partial class PROVEEDORESSview : UserControl
    {
        private DataTable tablaProductosBD;
        private BindingSource bindingSourceBD;

        public PROVEEDORESSview()
        {
            InitializeComponent();
        }

        private void PRODUCTOSview_Load(object sender, EventArgs e)
        {
            InicializarDatosSimulados();
        }

        private void InicializarDatosSimulados()
        {
            // A) Definimos columnas idénticas a las que tendrá la BDD
            tablaProductosBD = new DataTable();
            tablaProductosBD.Columns.Add("id_producto", typeof(int));
            tablaProductosBD.Columns.Add("nombre_producto", typeof(string));
            tablaProductosBD.Columns.Add("precio", typeof(decimal));
            tablaProductosBD.Columns.Add("stock", typeof(int));

            // B) Datos de prueba (Mock data) para probar el buscador dinámico
            tablaProductosBD.Rows.Add(1, "Papas", 100.50, 20);
            tablaProductosBD.Rows.Add(2, "Papas fritas", 150.00, 15);
            tablaProductosBD.Rows.Add(3, "Papas con cheddar", 250.00, 8);
            tablaProductosBD.Rows.Add(4, "Manzana", 80.00, 50);
            tablaProductosBD.Rows.Add(5, "Carne picada", 650.00, 12);

            // C) Vinculamos al BindingSource y este al DataGridView de tu diseñador (dataGridView1)
            bindingSourceBD = new BindingSource();
            bindingSourceBD.DataSource = tablaProductosBD;
            dataGridView1.DataSource = bindingSourceBD;
        }

        // 3. BUSCADOR DINÁMICO ("As-you-type") usando tu textBox1
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (bindingSourceBD == null) return;

            string textoBusqueda = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(textoBusqueda))
            {
                // Si borras el texto, muestra todos los productos de nuevo
                bindingSourceBD.Filter = string.Empty;
            }
            else
            {
                // Filtra automáticamente en tiempo real usando la columna "nombre_producto"
                bindingSourceBD.Filter = string.Format("nombre_producto LIKE '{0}%'", textoBusqueda);
            }
        }

        private void PRODUCTOS_L_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}