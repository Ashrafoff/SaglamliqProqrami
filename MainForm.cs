using System;
using System.Windows.Forms;

namespace SaglamliqProqrami
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        // Proqram açılan anda bugünkü tarixi göstəririk və yaddaşdakı məlumatları yükləyirik
        private void MainForm_Load(object sender, EventArgs e)
        {
            lblDate.Text = DateTime.Now.ToString("dd.MM.yyyy");
            HealthData.MelumatlariYukle();
            StatistikaniYenile();
        }

        // Əsas menyudakı canlı statistika zolağını yeniləyən köməkçi metod
        private void StatistikaniYenile()
        {
            string bkiText = HealthData.SonBki > 0
                ? $"{HealthData.SonBki:F1} ({HealthData.SonVeziyyet})"
                : "Hesablanmayıb";

            string kaloriText = HealthData.GundelikKalori > 0
                ? $"{HealthData.GundelikKalori} kkal"
                : "—";

            lblStatSummary.Text = $"BKİ: {bkiText}   |   Kalori: {kaloriText}   |   Su: {HealthData.IcilenSu} / {HealthData.SuHedefi} ml";
        }

        // BKİ formasını açır, bağlandıqdan sonra isə əsas pəncərədəki statistikanı yeniləyir
        private void btnOpenBmi_Click(object sender, EventArgs e)
        {
            BmiForm bmiForm = new BmiForm();
            bmiForm.ShowDialog();
            StatistikaniYenile();
        }

        // Su formasını açır, bağlandıqdan sonra isə əsas pəncərədəki statistikanı yeniləyir
        private void btnOpenWater_Click(object sender, EventArgs e)
        {
            WaterForm waterForm = new WaterForm();
            waterForm.ShowDialog();
            StatistikaniYenile();
        }

        // Proqramdan çıxmazdan əvvəl bütün məlumatları fayla saxlayır
        private void btnExit_Click(object sender, EventArgs e)
        {
            HealthData.MelumatlariSaxla();
            Application.Exit();
        }
    }
}