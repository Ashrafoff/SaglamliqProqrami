using System;
using System.Drawing;
using System.Windows.Forms;

namespace SaglamliqProqrami
{
    public partial class BmiForm : Form
    {
        public BmiForm()
        {
            InitializeComponent();
        }

        // "Hesabla" düyməsinə basıldıqda BKİ, ideal çəki və kalori norması hesablanır
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // TryParse istifadəçinin daxil etdiyi dəyərlərin düzgün rəqəm olub-olmadığını yoxlayır
            if (!double.TryParse(txtHeight.Text.Replace('.', ','), out double boySm) || boySm <= 0 ||
                !double.TryParse(txtWeight.Text.Replace('.', ','), out double cekiKq) || cekiKq <= 0 ||
                !int.TryParse(txtAge.Text, out int yas) || yas <= 0)
            {
                MessageBox.Show("Zəhmət olmasa boy, çəki və yaşı düzgün rəqəmlərlə daxil edin.",
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Boyu santimetrdən metrə çeviririk (məs: 175 sm -> 1.75 m)
            double boyMetr = boySm / 100.0;

            // BKİ düsturu: Çəki / (Boy * Boy)
            double bki = cekiKq / (boyMetr * boyMetr);

            // Normal BKİ (18.5 - 24.9) aralığına əsasən ideal çəki hesablanır
            double minIdeal = 18.5 * boyMetr * boyMetr;
            double maxIdeal = 24.9 * boyMetr * boyMetr;

            // Mifflin-St Jeor düsturu ilə gündəlik kalori norması (orta aktivlik: 1.375)
            double bmr = cmbGender.SelectedIndex == 0
                ? (10 * cekiKq) + (6.25 * boySm) - (5 * yas) + 5     // Kişi üçün
                : (10 * cekiKq) + (6.25 * boySm) - (5 * yas) - 161;  // Qadın üçün

            int kalori = (int)Math.Round(bmr * 1.375);

            // BKİ dəyərinə uyğun vəziyyət mətni və sol zolağın rəngini seçirik
            string veziyyet;
            Color reng;

            if (bki < 18.5)
            {
                veziyyet = "Arıq çəki";
                reng = Color.FromArgb(245, 158, 11); // Narıncı
            }
            else if (bki < 25)
            {
                veziyyet = "Normal çəki";
                reng = Color.FromArgb(16, 185, 129); // Yaşıl
            }
            else if (bki < 30)
            {
                veziyyet = "Artıq çəki";
                reng = Color.FromArgb(245, 158, 11); // Narıncı
            }
            else
            {
                veziyyet = "Piylənmə";
                reng = Color.FromArgb(239, 68, 68); // Qırmızı
            }

            // Nəticələri ortaq HealthData sinfinə və fayla saxlayırıq
            HealthData.SonBki = bki;
            HealthData.SonVeziyyet = veziyyet;
            HealthData.GundelikKalori = kalori;
            HealthData.MelumatlariSaxla();

            // Nəticəni ekranda göstəririk
            lblResult.Text = $"BKİ: {bki:F1} ({veziyyet})\r\n" +
                             $"İdeal çəki: {minIdeal:F1} – {maxIdeal:F1} kq\r\n" +
                             $"Günlük kalori norması: {kalori} kkal";
            lblResult.ForeColor = reng;
            pnlResultStripe.BackColor = reng;
        }

        // Xanaları və nəticə kartını başlanğıc vəziyyətinə qaytarır
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtHeight.Clear();
            txtWeight.Clear();
            txtAge.Clear();
            lblResult.Text = "Nəticə burada görünəcək";
            lblResult.ForeColor = Color.FromArgb(100, 116, 139);
            pnlResultStripe.BackColor = Color.FromArgb(148, 163, 184);
        }

        // Formanı bağlayıb əsas menyuya qayıdır
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}