using System;
using System.Drawing;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace KioscoRecreoFinal
{
    public partial class LoadingForm : Form
    {
        private Timer fadeInTimer;
        private Timer fadeOutTimer;
        private double opacity = 0;
        public LoadingForm()
        {
            InitializeComponent();
            this.Opacity = 0;
            this.StartPosition = FormStartPosition.CenterScreen;
            CargarLogo();
            fadeInTimer = new Timer();
            fadeInTimer.Interval = 20;
            fadeInTimer.Tick += FadeInTimer_Tick;
            fadeInTimer.Start();
        }

        private void CargarLogo()
        {
            string logoPath = System.IO.Path.Combine(Application.StartupPath, "..", "..", "..", "img", "logo.png");
            if (!System.IO.File.Exists(logoPath))
            {
                logoPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "img", "logo.png");
            }
            if (System.IO.File.Exists(logoPath))
            {
                pictureBoxLogo.Image = Image.FromFile(logoPath);
            }
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void FadeInTimer_Tick(object sender, EventArgs e)
        {
            opacity += 0.05;
            this.Opacity = opacity;
            if (opacity >= 1)
            {
                fadeInTimer.Stop();
                Timer waitTimer = new Timer();
                waitTimer.Interval = 1000;
                waitTimer.Tick += (s, ev) => { waitTimer.Stop(); IniciarFadeOut(); };
                waitTimer.Start();
            }
        }

        private void IniciarFadeOut()
        {
            fadeOutTimer = new Timer();
            fadeOutTimer.Interval = 20;
            fadeOutTimer.Tick += FadeOutTimer_Tick;
            fadeOutTimer.Start();
        }

        private void FadeOutTimer_Tick(object sender, EventArgs e)
        {
            opacity -= 0.05;
            this.Opacity = opacity;
            if (opacity <= 0)
            {
                fadeOutTimer.Stop();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
