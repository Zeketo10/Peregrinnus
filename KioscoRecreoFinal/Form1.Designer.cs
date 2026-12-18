namespace KioscoRecreoFinal
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            panel2 = new Panel();
            tableLayoutPanel3 = new TableLayoutPanel();
            HISTORIAL = new Button();
            STOCK = new Button();
            panel3 = new Panel();
            ContentPanel = new Panel();
            panel1 = new Panel();
            PRODUCTOS_L = new Label();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            panel3.SuspendLayout();
            ContentPanel.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.FromArgb(200, 200, 190);
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 1);
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(1);
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 67F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tableLayoutPanel1.Size = new Size(800, 450);
            tableLayoutPanel1.TabIndex = 0;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint_1;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(panel2, 0, 0);
            tableLayoutPanel2.Controls.Add(panel3, 1, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(1, 68);
            tableLayoutPanel2.Margin = new Padding(0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(798, 380);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(25, 25, 25);
            panel2.Controls.Add(tableLayoutPanel3);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(120, 381);
            panel2.TabIndex = 0;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.BackColor = Color.FromArgb(25, 25, 25);
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Controls.Add(HISTORIAL, 0, 2);
            tableLayoutPanel3.Controls.Add(STOCK, 0, 1);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(0, 0);
            tableLayoutPanel3.Margin = new Padding(0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 5;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Size = new Size(120, 380);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // HISTORIAL
            // 
            HISTORIAL.Dock = DockStyle.Fill;
            HISTORIAL.FlatAppearance.BorderSize = 0;
            HISTORIAL.FlatAppearance.MouseDownBackColor = Color.FromArgb(54, 69, 79);
            HISTORIAL.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 69, 79);
            HISTORIAL.FlatStyle = FlatStyle.Flat;
            HISTORIAL.Font = new Font("Bahnschrift Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            HISTORIAL.ForeColor = Color.FromArgb(248, 244, 236);
            HISTORIAL.Location = new Point(0, 169);
            HISTORIAL.Margin = new Padding(10, 5, 10, 5);
            HISTORIAL.Name = "HISTORIAL";
            HISTORIAL.Size = new Size(100, 40);
            HISTORIAL.TabIndex = 1;
            HISTORIAL.Text = "HISTORIAL";
            HISTORIAL.UseVisualStyleBackColor = true;
            HISTORIAL.Click += HISTORIAL_Click;
            // 
            // STOCK
            // 
            STOCK.Dock = DockStyle.Fill;
            STOCK.FlatAppearance.BorderSize = 0;
            STOCK.FlatAppearance.MouseDownBackColor = Color.FromArgb(54, 69, 79);
            STOCK.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 69, 79);
            STOCK.FlatStyle = FlatStyle.Flat;
            STOCK.Font = new Font("Bahnschrift Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            STOCK.ForeColor = Color.FromArgb(248, 244, 236);
            STOCK.Location = new Point(0, 124);
            STOCK.Margin = new Padding(10, 5, 10, 5);
            STOCK.Name = "STOCK";
            STOCK.Size = new Size(100, 40);
            STOCK.TabIndex = 2;
            STOCK.Text = "STOCK";
            STOCK.UseVisualStyleBackColor = true;
            STOCK.Click += STOCK_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.MintCream;
            panel3.Controls.Add(ContentPanel);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(120, 0);
            panel3.Margin = new Padding(0);
            panel3.Name = "panel3";
            panel3.Size = new Size(678, 380);
            panel3.TabIndex = 1;
            // 
            // ContentPanel
            // 
            ContentPanel.BackColor = Color.FromArgb(53, 56, 57);
            ContentPanel.Controls.Add(PRODUCTOS_L);
            ContentPanel.Dock = DockStyle.Fill;
            ContentPanel.Location = new Point(0, 0);
            ContentPanel.Margin = new Padding(0);
            ContentPanel.Name = "ContentPanel";
            ContentPanel.Size = new Size(678, 380);
            ContentPanel.TabIndex = 0;
            ContentPanel.Paint += ContentPanel_Paint;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(25, 25, 25);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(1, 1);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Size = new Size(798, 65);
            panel1.TabIndex = 1;
            panel1.Paint += panel1_Paint;
            // 
            // PRODUCTOS_L
            // 
            PRODUCTOS_L.AutoSize = true;
            PRODUCTOS_L.BackColor = Color.Transparent;
            PRODUCTOS_L.Cursor = Cursors.No;
            PRODUCTOS_L.FlatStyle = FlatStyle.Flat;
            PRODUCTOS_L.Font = new Font("Bahnschrift Condensed", 27F);
            PRODUCTOS_L.ForeColor = Color.FromArgb(248, 244, 236);
            PRODUCTOS_L.Location = new Point(0, 0);
            PRODUCTOS_L.Name = "PRODUCTOS_L";
            PRODUCTOS_L.Size = new Size(154, 43);
            PRODUCTOS_L.TabIndex = 1;
            PRODUCTOS_L.Text = "BIENVENIDO";
            PRODUCTOS_L.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tableLayoutPanel1);
            Name = "Form1";
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            panel2.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ContentPanel.ResumeLayout(false);
            ContentPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private Panel panel2;
        private Panel panel3;
        private Panel panel1;
        private Panel ContentPanel;
        private TableLayoutPanel tableLayoutPanel3;
        private Button HISTORIAL;
        private Button STOCK;
        private Label PRODUCTOS_L;
    }
}
