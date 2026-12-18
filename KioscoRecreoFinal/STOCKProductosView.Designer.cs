namespace KioscoRecreoFinal
{
    partial class STOCKProductosView
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            textBox1 = new TextBox();
            panelGrid = new Panel();
            dataGridView1 = new DataGridView();
            panelBoton = new Panel();
            btnAñadir = new Button();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panelBoton.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 0);
            tableLayoutPanel1.Controls.Add(panelGrid, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(842, 285);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(textBox1, 1, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Margin = new Padding(0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(842, 50);
            tableLayoutPanel2.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            textBox1.BackColor = Color.FromArgb(53, 56, 57);
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Bahnschrift Condensed", 20F);
            textBox1.ForeColor = Color.FromArgb(248, 244, 236);
            textBox1.Location = new Point(421, 5);
            textBox1.Margin = new Padding(0);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "| Ingrese nombre, codigo de barras o categoria";
            textBox1.Size = new Size(421, 40);
            textBox1.TabIndex = 1;
            // 
            // panelGrid
            // 
            panelGrid.Controls.Add(dataGridView1);
            panelGrid.Controls.Add(panelBoton);
            panelGrid.Dock = DockStyle.Fill;
            panelGrid.Location = new Point(0, 50);
            panelGrid.Margin = new Padding(0);
            panelGrid.Name = "panelGrid";
            panelGrid.Size = new Size(842, 235);
            panelGrid.TabIndex = 2;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.BackgroundColor = Color.FromArgb(53, 56, 57);
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(53, 56, 57);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(248, 244, 236);
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Bahnschrift Condensed", 14F);
            dataGridView1.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(53, 56, 57);
            dataGridView1.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(248, 244, 236);
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(53, 56, 57);
            dataGridView1.DefaultCellStyle.ForeColor = Color.FromArgb(248, 244, 236);
            dataGridView1.DefaultCellStyle.Font = new Font("Bahnschrift Condensed", 13F);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(54, 69, 79);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.FromArgb(248, 244, 236);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(200, 200, 190);
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Margin = new Padding(0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dataGridView1.Size = new Size(842, 235);
            dataGridView1.TabIndex = 0;
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            // 
            // panelBoton
            // 
            panelBoton.Controls.Add(btnEliminar);
            panelBoton.Controls.Add(btnAñadir);
            panelBoton.Dock = DockStyle.Bottom;
            panelBoton.Location = new Point(0, 195);
            panelBoton.Margin = new Padding(0);
            panelBoton.Name = "panelBoton";
            panelBoton.Size = new Size(842, 40);
            panelBoton.TabIndex = 1;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = AnchorStyles.Right;
            btnEliminar.BackColor = Color.Transparent;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatAppearance.MouseDownBackColor = Color.FromArgb(54, 69, 79);
            btnEliminar.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 69, 79);
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Bahnschrift Condensed", 16F);
            btnEliminar.ForeColor = Color.FromArgb(248, 244, 236);
            btnEliminar.Location = new Point(542, 5);
            btnEliminar.Margin = new Padding(0);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(100, 30);
            btnEliminar.TabIndex = 1;
            btnEliminar.Text = "eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnAñadir
            // 
            btnAñadir.Anchor = AnchorStyles.Right;
            btnAñadir.BackColor = Color.Transparent;
            btnAñadir.FlatAppearance.BorderSize = 0;
            btnAñadir.FlatAppearance.MouseDownBackColor = Color.FromArgb(54, 69, 79);
            btnAñadir.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 69, 79);
            btnAñadir.FlatStyle = FlatStyle.Flat;
            btnAñadir.Font = new Font("Bahnschrift Condensed", 16F);
            btnAñadir.ForeColor = Color.FromArgb(248, 244, 236);
            btnAñadir.Location = new Point(642, 5);
            btnAñadir.Margin = new Padding(0);
            btnAñadir.Name = "btnAñadir";
            btnAñadir.Size = new Size(100, 30);
            btnAñadir.TabIndex = 0;
            btnAñadir.Text = "añadir";
            btnAñadir.UseVisualStyleBackColor = false;
            btnAñadir.Click += btnAñadir_Click;
            // 
            // STOCKProductosView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(53, 56, 57);
            Controls.Add(tableLayoutPanel1);
            Name = "STOCKProductosView";
            Size = new Size(842, 285);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panelBoton.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private TextBox textBox1;
        private Panel panelGrid;
        private DataGridView dataGridView1;
        private Panel panelBoton;
        private Button btnAñadir;
        private Button btnEliminar = new Button();
    }
}
