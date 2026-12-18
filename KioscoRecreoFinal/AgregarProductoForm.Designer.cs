namespace KioscoRecreoFinal
{
    partial class AgregarProductoForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblCodigoBarras = new Label();
            txtCodigoBarras = new TextBox();
            lblPrecio = new Label();
            txtPrecio = new TextBox();
            lblStock = new Label();
            txtStock = new TextBox();
            lblCategoria = new Label();
            txtCategoria = new TextBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Bahnschrift Condensed", 24F);
            lblTitulo.ForeColor = Color.FromArgb(248, 244, 236);
            lblTitulo.Location = new Point(12, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(197, 39);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Agregar Producto";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Bahnschrift Condensed", 14F);
            lblNombre.ForeColor = Color.FromArgb(248, 244, 236);
            lblNombre.Location = new Point(12, 65);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(64, 23);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.FromArgb(53, 56, 57);
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Font = new Font("Bahnschrift Condensed", 14F);
            txtNombre.ForeColor = Color.FromArgb(248, 244, 236);
            txtNombre.Location = new Point(12, 91);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(376, 30);
            txtNombre.TabIndex = 2;
            // 
            // lblCodigoBarras
            // 
            lblCodigoBarras.AutoSize = true;
            lblCodigoBarras.Font = new Font("Bahnschrift Condensed", 14F);
            lblCodigoBarras.ForeColor = Color.FromArgb(248, 244, 236);
            lblCodigoBarras.Location = new Point(12, 134);
            lblCodigoBarras.Name = "lblCodigoBarras";
            lblCodigoBarras.Size = new Size(102, 23);
            lblCodigoBarras.TabIndex = 3;
            lblCodigoBarras.Text = "Codigo de Barra";
            // 
            // txtCodigoBarras
            // 
            txtCodigoBarras.BackColor = Color.FromArgb(53, 56, 57);
            txtCodigoBarras.BorderStyle = BorderStyle.FixedSingle;
            txtCodigoBarras.Font = new Font("Bahnschrift Condensed", 14F);
            txtCodigoBarras.ForeColor = Color.FromArgb(248, 244, 236);
            txtCodigoBarras.Location = new Point(12, 160);
            txtCodigoBarras.Name = "txtCodigoBarras";
            txtCodigoBarras.Size = new Size(376, 30);
            txtCodigoBarras.TabIndex = 4;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Bahnschrift Condensed", 14F);
            lblPrecio.ForeColor = Color.FromArgb(248, 244, 236);
            lblPrecio.Location = new Point(12, 203);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(52, 23);
            lblPrecio.TabIndex = 5;
            lblPrecio.Text = "Precio";
            // 
            // txtPrecio
            // 
            txtPrecio.BackColor = Color.FromArgb(53, 56, 57);
            txtPrecio.BorderStyle = BorderStyle.FixedSingle;
            txtPrecio.Font = new Font("Bahnschrift Condensed", 14F);
            txtPrecio.ForeColor = Color.FromArgb(248, 244, 236);
            txtPrecio.Location = new Point(12, 229);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(376, 30);
            txtPrecio.TabIndex = 6;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Font = new Font("Bahnschrift Condensed", 14F);
            lblStock.ForeColor = Color.FromArgb(248, 244, 236);
            lblStock.Location = new Point(12, 272);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(93, 23);
            lblStock.TabIndex = 7;
            lblStock.Text = "Stock Inicial";
            // 
            // txtStock
            // 
            txtStock.BackColor = Color.FromArgb(53, 56, 57);
            txtStock.BorderStyle = BorderStyle.FixedSingle;
            txtStock.Font = new Font("Bahnschrift Condensed", 14F);
            txtStock.ForeColor = Color.FromArgb(248, 244, 236);
            txtStock.Location = new Point(12, 298);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(376, 30);
            txtStock.TabIndex = 8;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Bahnschrift Condensed", 14F);
            lblCategoria.ForeColor = Color.FromArgb(248, 244, 236);
            lblCategoria.Location = new Point(12, 341);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(71, 23);
            lblCategoria.TabIndex = 9;
            lblCategoria.Text = "Categoria";
            // 
            // txtCategoria
            // 
            txtCategoria.BackColor = Color.FromArgb(53, 56, 57);
            txtCategoria.BorderStyle = BorderStyle.FixedSingle;
            txtCategoria.Font = new Font("Bahnschrift Condensed", 14F);
            txtCategoria.ForeColor = Color.FromArgb(248, 244, 236);
            txtCategoria.Location = new Point(12, 367);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.Size = new Size(376, 30);
            txtCategoria.TabIndex = 10;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(25, 25, 25);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Bahnschrift Condensed", 14F);
            btnGuardar.ForeColor = Color.FromArgb(248, 244, 236);
            btnGuardar.Location = new Point(213, 417);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(85, 35);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(25, 25, 25);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Bahnschrift Condensed", 14F);
            btnCancelar.ForeColor = Color.FromArgb(248, 244, 236);
            btnCancelar.Location = new Point(304, 417);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(85, 35);
            btnCancelar.TabIndex = 12;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // AgregarProductoForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(53, 56, 57);
            ClientSize = new Size(404, 464);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(txtCategoria);
            Controls.Add(lblCategoria);
            Controls.Add(txtStock);
            Controls.Add(lblStock);
            Controls.Add(txtPrecio);
            Controls.Add(lblPrecio);
            Controls.Add(txtCodigoBarras);
            Controls.Add(lblCodigoBarras);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AgregarProductoForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            Text = "Agregar Producto";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitulo;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblCodigoBarras;
        private TextBox txtCodigoBarras;
        private Label lblPrecio;
        private TextBox txtPrecio;
        private Label lblStock;
        private TextBox txtStock;
        private Label lblCategoria;
        private TextBox txtCategoria;
        private Button btnGuardar;
        private Button btnCancelar;
    }
}
