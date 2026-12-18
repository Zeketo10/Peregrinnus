namespace KioscoRecreoFinal
{
    partial class STOCKview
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
            headerPanel = new Panel();
            flowLayoutPanelHeader = new FlowLayoutPanel();
            btnStockSub = new Button();
            btnProveedoresSub = new Button();
            contentSubPanel = new Panel();
            tableLayoutPanel1.SuspendLayout();
            headerPanel.SuspendLayout();
            flowLayoutPanelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(headerPanel, 0, 0);
            tableLayoutPanel1.Controls.Add(contentSubPanel, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(842, 335);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(53, 56, 57);
            headerPanel.Controls.Add(flowLayoutPanelHeader);
            headerPanel.Dock = DockStyle.Fill;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Margin = new Padding(0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(842, 50);
            headerPanel.TabIndex = 0;
            // 
            // flowLayoutPanelHeader
            // 
            flowLayoutPanelHeader.AutoSize = true;
            flowLayoutPanelHeader.BackColor = Color.Transparent;
            flowLayoutPanelHeader.Controls.Add(btnStockSub);
            flowLayoutPanelHeader.Controls.Add(btnProveedoresSub);
            flowLayoutPanelHeader.Dock = DockStyle.Fill;
            flowLayoutPanelHeader.Location = new Point(0, 0);
            flowLayoutPanelHeader.Margin = new Padding(0);
            flowLayoutPanelHeader.Name = "flowLayoutPanelHeader";
            flowLayoutPanelHeader.Padding = new Padding(10, 5, 10, 5);
            flowLayoutPanelHeader.Size = new Size(842, 50);
            flowLayoutPanelHeader.TabIndex = 0;
            flowLayoutPanelHeader.WrapContents = false;
            // 
            // btnStockSub
            // 
            btnStockSub.AutoSize = true;
            btnStockSub.BackColor = Color.Transparent;
            btnStockSub.FlatAppearance.BorderSize = 0;
            btnStockSub.FlatAppearance.MouseDownBackColor = Color.FromArgb(54, 69, 79);
            btnStockSub.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 69, 79);
            btnStockSub.FlatStyle = FlatStyle.Flat;
            btnStockSub.Font = new Font("Bahnschrift Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnStockSub.ForeColor = Color.FromArgb(248, 244, 236);
            btnStockSub.Location = new Point(13, 8);
            btnStockSub.Margin = new Padding(3, 3, 15, 3);
            btnStockSub.Name = "btnStockSub";
            btnStockSub.Size = new Size(65, 34);
            btnStockSub.TabIndex = 0;
            btnStockSub.Text = "STOCK";
            btnStockSub.UseVisualStyleBackColor = false;
            btnStockSub.Click += btnStockSub_Click;
            // 
            // btnProveedoresSub
            // 
            btnProveedoresSub.AutoSize = true;
            btnProveedoresSub.BackColor = Color.Transparent;
            btnProveedoresSub.FlatAppearance.BorderSize = 0;
            btnProveedoresSub.FlatAppearance.MouseDownBackColor = Color.FromArgb(54, 69, 79);
            btnProveedoresSub.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 69, 79);
            btnProveedoresSub.FlatStyle = FlatStyle.Flat;
            btnProveedoresSub.Font = new Font("Bahnschrift Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnProveedoresSub.ForeColor = Color.FromArgb(248, 244, 236);
            btnProveedoresSub.Location = new Point(96, 8);
            btnProveedoresSub.Margin = new Padding(3);
            btnProveedoresSub.Name = "btnProveedoresSub";
            btnProveedoresSub.Size = new Size(110, 34);
            btnProveedoresSub.TabIndex = 1;
            btnProveedoresSub.Text = "PROVEEDORES";
            btnProveedoresSub.UseVisualStyleBackColor = false;
            btnProveedoresSub.Click += btnProveedoresSub_Click;
            // 
            // contentSubPanel
            // 
            contentSubPanel.BackColor = Color.FromArgb(53, 56, 57);
            contentSubPanel.Dock = DockStyle.Fill;
            contentSubPanel.Location = new Point(0, 50);
            contentSubPanel.Margin = new Padding(0);
            contentSubPanel.Name = "contentSubPanel";
            contentSubPanel.Size = new Size(842, 285);
            contentSubPanel.TabIndex = 1;
            // 
            // STOCKview
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(53, 56, 57);
            Controls.Add(tableLayoutPanel1);
            Name = "STOCKview";
            Size = new Size(842, 335);
            tableLayoutPanel1.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            flowLayoutPanelHeader.ResumeLayout(false);
            flowLayoutPanelHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Panel headerPanel;
        private FlowLayoutPanel flowLayoutPanelHeader;
        private Button btnStockSub;
        private Button btnProveedoresSub;
        private Panel contentSubPanel;
    }
}
