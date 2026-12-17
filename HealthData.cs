using System;
using System.IO;
using System.Text;

namespace SaglamliqProqrami
{
    // Bu sinif bütün formaların ortaq istifadə etdiyi məlumatları saxlayır.
    // static olduğu üçün obyekt yaratmadan birbaşa HealthData.IcilenSu kimi müraciət edirik.
    public static class HealthData
    {
        public static double SonBki { get; set; } = 0;
        public static string SonVeziyyet { get; set; } = "Hesablanmayıb";
        public static int GundelikKalori { get; set; } = 0;
        public static int IcilenSu { get; set; } = 0;
        public static int SuHedefi { get; set; } = 2000;

        // Məlumatların saxlanacağı faylın adı (proqramın yerləşdiyi qovluqda yaranır)
        private static readonly string DataFayli = "saglamliq_data.txt";

        // Məlumatları fayla yazır ki, proqram bağlansa da itməsin
        public static void MelumatlariSaxla()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(SonBki.ToString());
            sb.AppendLine(SonVeziyyet);
            sb.AppendLine(GundelikKalori.ToString());
            sb.AppendLine(IcilenSu.ToString());

            File.WriteAllText(DataFayli, sb.ToString(), Encoding.UTF8);
        }

        // Proqram açılanda əvvəlki məlumatları fayldan oxuyur
        public static void MelumatlariYukle()
        {
            // Əgər fayl hələ yaradılmayıbsa, xəta vermədən metoddan çıxırıq
            if (!File.Exists(DataFayli))
                return;

            string[] setirler = File.ReadAllLines(DataFayli, Encoding.UTF8);
            if (setirler.Length >= 4)
            {
                double.TryParse(setirler[0], out double bki);
                SonBki = bki;
                SonVeziyyet = setirler[1];

                int.TryParse(setirler[2], out int kalori);
                GundelikKalori = kalori;

                int.TryParse(setirler[3], out int su);
                IcilenSu = su;
            }
        }
    }
}