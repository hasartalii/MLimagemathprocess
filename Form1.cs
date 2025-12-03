using System;
using System.Drawing;
using System.Windows.Forms;

namespace MLimagemathprocess
{
    public partial class Form1 : Form
    {
        AdvancedModel _model = new AdvancedModel();
        Bitmap _resim;

        public Form1()
        {
            InitializeComponent();
        }

        // İŞTE HATA VEREN KISIM İÇİN ÇÖZÜM:
        // Bilgisayar bu kodu arıyor, bulamayınca patlıyordu.
        // Bunu buraya boş bile olsa ekleyince susacak.
        private void Form1_Load(object sender, EventArgs e)
        {
            // Burası bilerek boş bırakıldı. Hata almamak için gerekli.
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                _resim = new Bitmap(ofd.FileName);
                pictureBox1.Image = _resim;
                lblSonuc.Text = "Resim yüklendi.";
            }
        }

        private void btnAnalizEt_Click(object sender, EventArgs e)
        {
            if (_resim == null) return;

            // Arayüz donmasın diye
            Application.DoEvents();
            lblSonuc.Text = "Hesaplanıyor...";

            // 1. İstatistikleri Hesapla
            string rapor = _model.Predict(_resim);
            lblSonuc.Text = rapor;

            // 2. Gri Tona Çevir
            Bitmap griHal = _model.GriyeCevir(_resim);
            pictureBox1.Image = griHal;

            MessageBox.Show("İşlem tamamlandı: Resim Gri Tona çevrildi.");
        }
    }
}