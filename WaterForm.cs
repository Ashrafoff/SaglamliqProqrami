using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace SaglamliqProqrami
{
    public partial class WaterForm : Form
    {
        // 1 stəkan suyun ölçüsü (ml ilə)
        private const int StekanOlcusu = 250;

        public WaterForm()
        {
            InitializeComponent();
        }

        // Forma açıldıqda vərdişləri siyahıya əlavə edir və əvvəlki su miqdarını göstərir
        private void WaterForm_Load(object sender, EventArgs e)
        {
            clbHabits.Items.Add("Səhər 15 dəqiqə yüngül idman etmək");
            clbHabits.Items.Add("Səhər yeməyini ötürməmək");
            clbHabits.Items.Add("30 dəqiqə piyada gəzmək");
            clbHabits.Items.Add("Meyvə və tərəvəz qəbul etmək");
            clbHabits.Items.Add("7-8 saat keyfiyyətli yuxu almaq");

            SuEkraniYenile();
        }

        // "+ 1 Stəkan" düyməsinə basıldıqda suyu 250 ml artırır və dərhal fayla yazır
        private void btnAddWater_Click(object sender, EventArgs e)
        {
            HealthData.IcilenSu += StekanOlcusu;
            HealthData.MelumatlariSaxla();
            SuEkraniYenile();

            // Hədəfə tam çatdıqda təbrik mesajı göstəririk
            if (HealthData.IcilenSu == HealthData.SuHedefi)
            {
                MessageBox.Show("Təbriklər! Gündəlik 2000 ml su hədəfinə çatdınız!",
                    "Hədəf tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Su sayğacını sıfırlayır və faylda da yeniləyir
        private void btnResetWater_Click(object sender, EventArgs e)
        {
            HealthData.IcilenSu = 0;
            HealthData.MelumatlariSaxla();
            SuEkraniYenile();
        }

        // Ekrandakı yazını və ProgressBar-ı yeniləyən köməkçi metod
        private void SuEkraniYenile()
        {
            int stekanSayi = HealthData.IcilenSu / StekanOlcusu;
            lblWater.Text = $"İçilən su: {HealthData.IcilenSu} ml / {HealthData.SuHedefi} ml ({stekanSayi} stəkan)";

            // ProgressBar maksimum dəyəri keçərsə xəta verməsin deyə Math.Min istifadə edirik
            prgWater.Value = Math.Min(HealthData.IcilenSu, prgWater.Maximum);
        }

        // Bütün bölmələrin nəticələrini birləşdirib .txt hesabat kimi kompüterə saxlayır
        private void btnSaveReport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Mətn faylı (*.txt)|*.txt";
                sfd.FileName = $"Saglamliq_Hesabati_{DateTime.Now:yyyy-MM-dd}.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("=== GÜNDƏLİK SAĞLAMLIQ HESABATI ===");
                    sb.AppendLine("Tarix: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                    sb.AppendLine();
                    sb.AppendLine($"BKİ: {(HealthData.SonBki > 0 ? HealthData.SonBki.ToString("F1") : "Hesablanmayıb")} ({HealthData.SonVeziyyet})");
                    sb.AppendLine($"Günlük kalori norması: {(HealthData.GundelikKalori > 0 ? HealthData.GundelikKalori + " kkal" : "—")}");
                    sb.AppendLine($"İçilən su: {HealthData.IcilenSu} ml / {HealthData.SuHedefi} ml");
                    sb.AppendLine();
                    sb.AppendLine("Sağlamlıq Vərdişləri:");

                    // Siyahıdakı bütün vərdişləri yoxlayıb işarələnənləri [+] ilə yazırıq
                    for (int i = 0; i < clbHabits.Items.Count; i++)
                    {
                        string isare = clbHabits.GetItemChecked(i) ? "[+]" : "[-]";
                        sb.AppendLine($"  {isare} {clbHabits.Items[i]}");
                    }

                    // UTF-8 ilə yazırıq ki, Azərbaycan hərfləri düzgün düşsün
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Tam hesabat uğurla saxlanıldı!", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // Formanı bağlayıb əsas menyuya qayıdır
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}