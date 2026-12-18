namespace KioscoRecreoFinal
{
    partial class HISTORIALview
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
            HISTORIAL_L = new Label();
            tableLayoutPanel2 = new TableLayoutPanel();
            textBox1 = new TextBox();
            dataGridView1 = new DataGridView();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(HISTORIAL_L, 0, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 1);
            tableLayoutPanel1.Controls.Add(dataGridView1, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(790, 352);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // HISTORIAL_L
            // 
            HISTORIAL_L.Anchor = AnchorStyles.None;
            HISTORIAL_L.AutoSize = true;
            HISTORIAL_L.Dock = DockStyle.Fill;
            HISTORIAL_L.Font = new Font("Bahnschrift Condensed", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            HISTORIAL_L.ForeColor = Color.FromArgb(248, 244, 236);
            HISTORIAL_L.Location = new Point(0, 0);
            HISTORIAL_L.Margin = new Padding(0);
            HISTORIAL_L.Name = "HISTORIAL_L";
            HISTORIAL_L.Size = new Size(790, 70);
            HISTORIAL_L.TabIndex = 0;
            HISTORIAL_L.Text = "HISTORIAL";
            HISTORIAL_L.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(textBox1, 1, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 70);
            tableLayoutPanel2.Margin = new Padding(0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(790, 50);
            tableLayoutPanel2.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            textBox1.BackColor = Color.FromArgb(53, 56, 57);
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Bahnschrift Condensed", 20F);
            textBox1.ForeColor = Color.FromArgb(248, 244, 236);
            textBox1.Location = new Point(395, 5);
            textBox1.Margin = new Padding(0);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "| Buscar en historial";
            textBox1.Size = new Size(395, 40);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged;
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
            dataGridView1.Location = new Point(0, 120);
            dataGridView1.Margin = new Padding(0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(790, 232);
            dataGridView1.TabIndex = 2;
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            // 
            // HISTORIALview
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(53, 56, 57);
            Controls.Add(tableLayoutPanel1);
            Name = "HISTORIALview";
            Size = new Size(790, 352);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label HISTORIAL_L;
        private TableLayoutPanel tableLayoutPanel2;
        private DataGridView dataGridView1;
        private TextBox textBox1;
    }
}
