using System;
using System.Windows.Forms;

namespace Restoran_Otomasyonu
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                OturumBilgi oturum;
                using (FormGiris giris = new FormGiris())
                {
                    if (giris.ShowDialog() != DialogResult.OK) return;
                    oturum = giris.Oturum;
                }

                using (FormAna ana = new FormAna())
                {
                    ana.OturumAc(oturum);
                    Application.Run(ana);
                    if (!ana.CikisYapildi) return;
                }
            }
        }
    }
}
