using System;
using System.Drawing;
using System.Windows.Forms;

namespace KioscoRecreoFinal
{
    public partial class Form1 : Form
    {
        private PictureBox logoPictureBox;
        public Form1()
        {
            InitializeComponent();
            AgregarLogo();
            MostrarPantallaCarga();
        }

        private void AgregarLogo()
        {
            logoPictureBox = new PictureBox();
            string logoPath = System.IO.Path.Combine(Application.StartupPath, "..", "..", "..", "img", "logo.png");
            if (!System.IO.File.Exists(logoPath))
            {
                logoPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "img", "logo.png");
            }
            if (System.IO.File.Exists(logoPath))
            {
                logoPictureBox.Image = Image.FromFile(logoPath);
            }
            logoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            logoPictureBox.Size = new Size(60, 60);
            logoPictureBox.Location = new Point(5, 3);
            logoPictureBox.BackColor = Color.Transparent;
            panel1.Controls.Add(logoPictureBox);
            logoPictureBox.BringToFront();
        }

        private void MostrarPantallaCarga()
        {
            LoadingForm loading = new LoadingForm();
            loading.ShowDialog(this);
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void HISTORIAL_Click(object sender, EventArgs e)
        {
            ContentPanel.Controls.Clear();

            HISTORIALview HISTORIAL = new HISTORIALview();

            HISTORIAL.Dock = DockStyle.Fill;

            ContentPanel.Controls.Add(HISTORIAL);
        }

        private void STOCK_Click(object sender, EventArgs e)
        {
            ContentPanel.Controls.Clear();

            STOCKview STOCK = new STOCKview();

            STOCK.Dock = DockStyle.Fill;

            ContentPanel.Controls.Add(STOCK);
        }

        private void ContentPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
