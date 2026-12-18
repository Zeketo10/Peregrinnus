namespace KioscoRecreoFinal
{
    partial class AgregarProveedorForm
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
            lblCUIL = new Label();
            txtCUIL = new TextBox();
            lblContacto = new Label();
            txtContacto = new TextBox();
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
            lblTitulo.Size = new Size(203, 39);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Agregar Proveedor";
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
            // lblCUIL
            // 
            lblCUIL.AutoSize = true;
            lblCUIL.Font = new Font("Bahnschrift Condensed", 14F);
            lblCUIL.ForeColor = Color.FromArgb(248, 244, 236);
            lblCUIL.Location = new Point(12, 134);
            lblCUIL.Name = "lblCUIL";
            lblCUIL.Size = new Size(40, 23);
            lblCUIL.TabIndex = 3;
            lblCUIL.Text = "CUIL";
            // 
            // txtCUIL
            // 
            txtCUIL.BackColor = Color.FromArgb(53, 56, 57);
            txtCUIL.BorderStyle = BorderStyle.FixedSingle;
            txtCUIL.Font = new Font("Bahnschrift Condensed", 14F);
            txtCUIL.ForeColor = Color.FromArgb(248, 244, 236);
            txtCUIL.Location = new Point(12, 160);
            txtCUIL.Name = "txtCUIL";
            txtCUIL.Size = new Size(376, 30);
            txtCUIL.TabIndex = 4;
            // 
            // lblContacto
            // 
            lblContacto.AutoSize = true;
            lblContacto.Font = new Font("Bahnschrift Condensed", 14F);
            lblContacto.ForeColor = Color.FromArgb(248, 244, 236);
            lblContacto.Location = new Point(12, 203);
            lblContacto.Name = "lblContacto";
            lblContacto.Size = new Size(69, 23);
            lblContacto.TabIndex = 5;
            lblContacto.Text = "Contacto";
            // 
            // txtContacto
            // 
            txtContacto.BackColor = Color.FromArgb(53, 56, 57);
            txtContacto.BorderStyle = BorderStyle.FixedSingle;
            txtContacto.Font = new Font("Bahnschrift Condensed", 14F);
            txtContacto.ForeColor = Color.FromArgb(248, 244, 236);
            txtContacto.Location = new Point(12, 229);
            txtContacto.Name = "txtContacto";
            txtContacto.Size = new Size(376, 30);
            txtContacto.TabIndex = 6;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(25, 25, 25);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Bahnschrift Condensed", 14F);
            btnGuardar.ForeColor = Color.FromArgb(248, 244, 236);
            btnGuardar.Location = new Point(213, 285);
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
            btnCancelar.Location = new Point(304, 285);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(85, 35);
            btnCancelar.TabIndex = 12;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // AgregarProveedorForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(53, 56, 57);
            ClientSize = new Size(404, 332);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(txtContacto);
            Controls.Add(lblContacto);
            Controls.Add(txtCUIL);
            Controls.Add(lblCUIL);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AgregarProveedorForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            Text = "Agregar Proveedor";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitulo;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblCUIL;
        private TextBox txtCUIL;
        private Label lblContacto;
        private TextBox txtContacto;
        private Button btnGuardar;
        private Button btnCancelar;
    }
}
