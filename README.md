🍽️ SEVGİDEN TATLAR · RESTORAN OTOMASYONU
1. BU UYGULAMA NE İŞE YARAR? 🎯

Bu program bir restoranın günlük işini bilgisayardan yönetmek için yapıldı.

Restoranda masa var 🪑, sipariş var 🧾, ödeme var 💳, stok var 📦.
Bunları kâğıtta tutmak karışıyor. Kim hangi masada oturdu,
hangi yemek gitti, hesap ödendi mi, stok bitti mi...
hepsini tek ekrandan görmek istiyoruz.

Uygulamanın adı Sevgiden Tatlar.
Yaptığı işler kısaca şunlar:

✅ Çalışan giriş yapar
✅ Masaları görür, boş masaya sipariş açar
✅ Siparişe ürün ekler, adedi değiştirir, satırı siler
✅ Hesabı nakit veya kart ile alır
✅ Fiş çıkarır 🖨️
✅ Ürün, kategori, müşteri ve çalışan kaydı tutar
✅ Raporlara bakar: en pahalı ürün, en çok satan ürün,
   en çok harcayan müşteri, en çok ürün alan müşteri
✅ Ürün fiyatı değişince veya ürün silinince geçmişi kaydeder

2. UYGULAMA NASIL YAPILDI? 🛠️

İki parça var. Biri ekran, biri veritabanı.

🖥️ Ekran tarafı
C# Windows Forms ile yazıldı.
Visual Studio'da açılan proje:
RestoranOtomasyonC\Restoran Otomasyonu.sln

Program .NET Framework 4.7.2 ile çalışır.
Pencereler, butonlar, tablolar ve menü bu tarafta durur.

🗄️ Veritabanı tarafı
SQL Server kullanıldı.
Veritabanının adı: RestoranOtomasyon
Sunucu adı bu ödevde: MSI

Tablolar, ilişkiler, stored procedure, trigger ve index
sql klasöründeki dosyalarla kuruldu:

1) 01_tablolar.sql          → 9 tabloyu oluşturur
2) 02_ornek_veriler.sql     → örnek kayıtları ekler
3) 03_index.sql             → indexleri ekler
4) 04_triggerler.sql        → triggerları ekler
5) 05_prosedurler_diger_tablolar.sql → CRUD yordamlarını ekler
6) 06_ozel_sorgular.sql     → rapor yordamlarını ekler

🔌 Program veritabanına nasıl bağlanır?
App.config içindeki bağlantı satırı ile bağlanır:

Data Source=MSI;
Initial Catalog=RestoranOtomasyon;
Integrated Security=True;
TrustServerCertificate=True

Yani program bilgisayardaki SQL Server'a gider,
RestoranOtomasyon veritabanını açar,
Windows hesabıyla giriş yapar.

📌 Önemli kural
Ekran, veritabanına düz SQL yazarak gitmez.
Her işlem stored procedure ile yapılır.
C# tarafında CommandType.StoredProcedure seçilir.
Query yazılmaz.

3. PROGRAM AÇILINCA NE OLUR? 🚀

Program.cs ilk çalışan dosyadır.

1. Önce giriş ekranı açılır. Dosyası FormGiris.cs
2. Çalışan listesi sp_CalisanRead ile gelir
3. Şifre yoktur. Listeden kişi seçilir
4. Giriş yapılınca FormAna açılır
5. Çıkış yapılırsa tekrar giriş ekranına dönülür

Girişteki kişi menüyü belirler 👤

👑 Müdür     → bütün ekranlar
👨‍🍳 Şef       → gösterge paneli ve ürünler
💵 Kasiyer   → panel, siparişler, ödemeler
🍽️ Garson    → masalar ve siparişler

Örnek kişiler:
Sümeyye Koçyiğit (Müdür)
Şerife Turhan (Şef)
Sümeyra Koçyiğit (Kasiyer)
Hasan Öztürk (Garson)
Zeynep Arslan (Garson)

4. EKRANLAR NE İŞE YARAR, NEYE BAĞLIDIR? 🧭

Ana pencere FormAna.cs dosyasındadır.
Soldaki menüden sayfalar açılır.

📊 Gösterge Paneli · SayfaPanel.cs
Restoranın özetini gösterir.
Ciro, sipariş sayısı, dolu masa, kritik stok burada durur.
Bağlı olduğu yordamlar:
sp_MasaRead, sp_SiparisRead, sp_OdemeRead, sp_UrunRead

🪑 Masalar · SayfaMasalar.cs
Masaları kart olarak gösterir.
Boş masadan sipariş açılır.
Bağlı olduğu yordamlar:
okuma  → sp_MasaRead, sp_SiparisRead
yazma  → sp_MasaCreate, sp_MasaUpdate, sp_MasaDelete

🧾 Siparişler · SayfaSiparisler.cs
Sipariş listesi ve siparişin içindeki ürünler burada durur.
Ürün ekleme, adet güncelleme, satır silme, iptal, silme yapılır.
Bağlı olduğu yordamlar:
okuma  → sp_SiparisRead, sp_SiparisDetayRead, sp_UrunRead
yazma  → sp_SiparisDetayCreate, sp_SiparisDetayUpdate,
         sp_SiparisDetayDelete, sp_SiparisCancel, sp_SiparisDelete

🆕 Yeni sipariş · FormSiparisYeni.cs
Boş masa, garson ve isteğe bağlı müşteri seçilir.
Bağlı olduğu yordam: sp_SiparisCreate

💳 Ödeme alma · FormOdemeAl.cs
Açık siparişin hesabı nakit veya kart ile alınır.
Bağlı olduğu yordam: sp_OdemeCreate

💰 Ödemeler · SayfaOdemeler.cs
Alınan ödemeler listelenir.
Tür değiştirilir veya ödeme silinir.
Bağlı olduğu yordamlar:
okuma  → sp_OdemeRead
yazma  → sp_OdemeUpdate, sp_OdemeDelete

🖨️ Fiş · Fis.cs
Hesap fişi Sevgiden Tatlar başlığıyla açılır.
Termal veya A4 seçilir, yazdırılır.
Bağlı olduğu yordamlar:
sp_SiparisRead, sp_SiparisDetayRead, sp_OdemeRead

📈 Raporlar · SayfaRaporlar.cs
Özel sorguların sonucu kart olarak görünür.
Ürün değişiklik geçmişi de burada listelenir.
Bağlı olduğu yordamlar:
sp_EnPahaliUrun
sp_EnCokSatanUrun
sp_EnCokHarcayanMusteri
sp_EnCokUrunSatinAlanMusteri
sp_UrunRead
sp_UrunLogRead

🛠️ Yönetim pencereleri
Bunlar ana menüden ayrı pencere olarak açılır.
TableAdapter kullanırlar. TableAdapter da stored procedure çağırır.

🍕 Ürünler      Form1  → sp_UrunCreate / Read / Update / Delete
📂 Kategoriler  Form2  → sp_KategoriCreate / Read / Update / Delete
👥 Müşteriler   Form3  → sp_MusteriCreate / Read / Update / Delete
👔 Çalışanlar   Form4  → sp_CalisanCreate / Read / Update / Delete

🧠 Ortak veri dosyası · Veri.cs
Yeni ekranlar veritabanına bu dosyadan gider.
Okuma Veri.Tablo ile, yazma Veri.Calistir ile yapılır.
Hepsi stored procedure çalıştırır.

5. VERİTABANINDA NE NEYE BAĞLIDIR? 🔗

Veritabanında 9 tablo var.
Hiçbiri tek başına kopuk durmuyor.
Bağlantıyı yabancı anahtar, yani FOREIGN KEY yapıyor.

📂 Kategoriler
Ürün grupları burada durur. Örnek: Çorbalar, Izgaralar.
Bu tablo başka tabloya bağlı değildir.
Urunler bu tabloya bağlanır.

🍕 Urunler  →  Kategoriler
Her ürün bir kategoriye aittir.
Bağlantı: Urunler.KategoriID = Kategoriler.KategoriID
İlişki adı: FK_Urunler_Kategoriler

🪑 Masalar
Masa numarası, kapasite ve boş/dolu durumu burada durur.
Siparisler bu tabloya bağlanır.

👥 Musteriler
Müşteri adı ve telefonu burada durur.
Siparisler bu tabloya bağlanır.
Müşteri seçilmezse sipariş misafir olur, MusteriID boş kalır.

👔 Calisanlar
Personel ve görevi burada durur.
Siparişi alan garson bu tablodan gelir.
Siparisler bu tabloya bağlanır.

🧾 Siparisler  →  Masalar, Musteriler, Calisanlar
Siparişin başlığıdır.
Hangi masa, hangi müşteri, hangi garson, tutar ve durum burada durur.
Bağlantılar:
Siparisler.MasaID     = Masalar.MasaID         FK_Siparisler_Masalar
Siparisler.MusteriID  = Musteriler.MusteriID   FK_Siparisler_Musteriler
Siparisler.CalisanID  = Calisanlar.CalisanID   FK_Siparisler_Calisanlar

Durumlar: Açık / Ödendi / İptal

📋 SiparisDetay  →  Siparisler, Urunler
Siparişin içindeki ürün satırlarıdır.
Hangi siparişe hangi üründen kaç adet gittiği burada durur.
Bağlantılar:
SiparisDetay.SiparisID = Siparisler.SiparisID  FK_SiparisDetay_Siparisler
SiparisDetay.UrunID    = Urunler.UrunID        FK_SiparisDetay_Urunler

💳 Odemeler  →  Siparisler
Tahsilat kaydıdır. Nakit veya kart olur.
Bağlantı:
Odemeler.SiparisID = Siparisler.SiparisID  FK_Odemeler_Siparisler

📝 UrunLog  →  Urunler
Ürün fiyatı değişince veya ürün silinince geçmiş burada durur.
Bağlantı:
UrunLog.UrunID = Urunler.UrunID  FK_UrunLog_Urunler
Ürün silinince log silinmez.
UrunID boşalır, ürün adı logda kalır.

Kısaca zincir şöyle 🔁

Kategoriler
    └── Urunler
            ├── SiparisDetay ── Siparisler ── Masalar
            │                      ├── Musteriler
            │                      ├── Calisanlar
            │                      └── Odemeler
            └── UrunLog

6. BİR SİPARİŞ BAŞTAN SONA NASIL İLERLER? 🛒

1. Garson giriş yapar 👤
2. Boş masa seçilir, sipariş açılır 🪑
   sp_SiparisCreate çalışır
   Sipariş Açık olur
   Trigger masayı Dolu yapar

3. Siparişe ürün eklenir 🍕
   sp_SiparisDetayCreate çalışır
   Trigger stoğu düşürür
   Trigger sipariş toplamını günceller

4. Hesap alınır 💳
   sp_OdemeCreate çalışır
   Trigger siparişi Ödendi yapar
   Başka açık sipariş yoksa masa Boş olur

5. İstenirse fiş yazdırılır 🖨️

6. Raporlar yeni satışa göre güncellenir 📈

İptal edilirse stok geri gelir.
Ödeme silinirse sipariş yeniden Açık olur, masa Dolu olur.

7. TRIGGER VE INDEX NE İŞE YARAR? ⚙️

Trigger, bir işlem olunca SQL Server'ın kendiliğinden çalıştırdığı koddur.
Biz ekrandan ayrıca "stoğu düş" demeyiz. Trigger bunu yapar.

🔔 trg_Urunler_Log
Ürün fiyatı değişince UrunLog tablosuna Fiyat Değişti yazar.

🔔 trg_Urunler_LogSil
Ürün silinmeden önce UrunLog tablosuna Silindi yazar, sonra ürünü siler.

🔔 trg_SiparisDetay_StokToplam
Siparişe ürün eklenince, adet değişince veya satır silinince
stoğu ve sipariş toplamını günceller.
Ödenmiş veya iptal siparişe ürün eklenmesini engeller.

🔔 trg_Siparisler_Takip
Sipariş açılınca masayı Dolu yapar.
Sipariş iptal olunca stoğu iade eder.
Başka açık sipariş yoksa masayı Boş yapar.

🔔 trg_Odemeler_Kapat
Ödeme alınınca siparişi Ödendi yapar.
Ödeme tutarı sipariş toplamına eşit değilse işlemi geri alır.

Index, aramayı hızlandıran yapıdır ⚡
Örnek: masaya göre sipariş aramak, tarihe göre ödeme bakmak.
Bizde 9 index var. Dosyası sql\03_index.sql

8. RAPORLAR NEREDEN GELİR? 📊

Raporlar ekranı hazır SQL sonucu göstermez.
Her kart bir stored procedure çağırır.

🥇 En pahalı ürün
sp_EnPahaliUrun
Örnek veride Kuzu Pirzola, 450 TL

🔥 En çok satan ürün
sp_EnCokSatanUrun
Örnek veride Adana Kebap

💸 En çok harcayan müşteri
sp_EnCokHarcayanMusteri
Örnek veride Mehmet Kaya

🛍️ En çok ürün satın alan müşteri
sp_EnCokUrunSatinAlanMusteri
Örnek veride Mehmet Kaya, 10 ürün

Bu dört sorgu yalnızca ödenmiş siparişlere bakar.
İptal veya açık sipariş rapora girmez.
En pahalı ürün ise menüdeki güncel fiyata bakar.

9. DOSYALAR BİRBİRİNE NASIL BAĞLI? 📁

sql klasörü
Veritabanını kurar. Program bu klasörü çalıştırmaz.
SQL bir kez kurulduktan sonra program stored procedure çağırır.

RestoranOtomasyonC klasörü
Görsel program burada durur.

Program.cs
Uygulamayı başlatır. Önce giriş, sonra ana ekran.

FormGiris.cs
Çalışan seçilir. Liste sp_CalisanRead ile gelir.

FormAna.cs
Sol menü ve sayfalar burada yönetilir.

SayfaPanel.cs, SayfaMasalar.cs, SayfaSiparisler.cs,
SayfaOdemeler.cs, SayfaRaporlar.cs
Ana ekrandaki sayfalardır.

Form1, Form2, Form3, Form4
Ürün, kategori, müşteri, çalışan pencereleridir.

Veri.cs
C# ile SQL Server arasındaki köprüdür.
Bağlantıyı App.config'den okur.
Stored procedure çalıştırır.

Fis.cs
Fiş önizleme ve yazdırmayı yapar.

Tema.cs ve Kontroller.cs
Renk, buton, kart ve tablo görünümünü verir.

RestoranDiyagram.png
Tabloların ilişki resmidir. Sunumda bunu açıp bağları gösteririm.

README.MD
Projeyi dışarıdan bakan birinin anlaması için yazılmış açıklamadır.
İçinde ekran görüntüleri vardır.

