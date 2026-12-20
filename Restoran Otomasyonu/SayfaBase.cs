using System;
using System.Windows.Forms;

namespace Restoran_Otomasyonu
{
    internal interface IAnaKabuk
    {
        void SayfaGoster(string anahtar);
        void YeniSiparisBaslat(int? masaID);
        void OdemeAl(int? siparisID);
        void SiparisiGoster(int siparisID);
        void AktifSayfayiYenile();
    }

    internal abstract class SayfaBase : UserControl
    {
        protected readonly IAnaKabuk Kabuk;

        protected SayfaBase(IAnaKabuk kabuk)
        {
            Kabuk = kabuk;
            DoubleBuffered = true;
            BackColor = Tema.ArkaPlan;
            Dock = DockStyle.Fill;
            Font = Tema.FontNormal;
            Margin = new Padding(0);
        }

        public abstract void Yenile();
    }

    internal static class Mesajlar
    {
        public static void Bilgi(IWin32Window sahip, string metin, string baslik = "Bilgi")
        {
            MessageBox.Show(sahip, metin, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Uyari(IWin32Window sahip, string metin, string baslik = "Uyarı")
        {
            MessageBox.Show(sahip, metin, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Hata(IWin32Window sahip, string baslik, Exception ex)
        {
            MessageBox.Show(sahip, baslik + "\n\n" + Veri.KullaniciMesaji(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void HataMetni(IWin32Window sahip, string baslik, string metin)
        {
            MessageBox.Show(sahip, baslik + "\n\n" + metin, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool Onay(IWin32Window sahip, string metin, string baslik = "Onay")
        {
            return MessageBox.Show(sahip, metin, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
