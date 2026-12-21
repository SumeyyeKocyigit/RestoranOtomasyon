# <b>🍽️ SEVGİDEN TATLAR · RESTORAN OTOMASYONU</b>

---

## <b>1. BU UYGULAMA NE İŞE YARAR? 🎯</b>

Bu program bir restoranın günlük işini bilgisayardan yönetmek için yapıldı.

Restoranda **masa** var 🪑, **sipariş** var 🧾, **ödeme** var 💳, **stok** var 📦. Bunları kâğıtta tutmak karışıyor. Kim hangi masada oturdu, hangi yemek gitti, hesap ödendi mi, stok bitti mi... hepsini tek ekrandan görmek istiyoruz.

Uygulamanın adı **Sevgiden Tatlar**. Yaptığı işler kısaca şunlar:

* **Giriş:** Çalışan giriş yapar
* **Masa Yönetimi:** Masaları görür, boş masaya sipariş açar
* **Sipariş İşlemleri:** Siparişe ürün ekler, adedi değiştirir, satırı siler
* **Tahsilat:** Hesabı nakit veya kart ile alır
* **Fiş Çıktısı:** Fiş çıkarır 🖨️
* **Kayıt Yönetimi:** Ürün, kategori, müşteri ve çalışan kaydı tutar
* **Raporlama:** Raporlara bakar: en pahalı ürün, en çok satan ürün, en çok harcayan müşteri, en çok ürün alan müşteri
* **Log Takibi:** Ürün fiyatı değişince veya ürün silinince geçmişi kaydeder

---

## <b>2. UYGULAMA NASIL YAPILDI? 🛠️</b>

İki parça var. Biri ekran, biri veritabanı.

### <b>🖥️ Ekran Tarafı</b>
* **Teknoloji:** C# Windows Forms ile yazıldı.
* **Proje Dosyası:** `RestoranOtomasyonC\Restoran Otomasyonu.sln` (Visual Studio'da açılır)
* **Altyapı:** `.NET Framework 4.7.2` ile çalışır. Pencereler, butonlar, tablolar ve menü bu tarafta durur.

### <b>🗄️ Veritabanı Tarafı</b>
* **Sistem:** SQL Server kullanıldı.
* **Veritabanı Adı:** `RestoranOtomasyon`
* **Sunucu Adı:** `MSI` (bu ödevde)

Tablolar, ilişkiler, stored procedure, trigger ve index `sql` klasöründeki dosyalarla kuruldu:

1. **`01_tablolar.sql`** → 9 tabloyu oluşturur
2. **`02_ornek_veriler.sql`** → örnek kayıtları ekler
3. **`03_index.sql`** → indexleri ekler
4. **`04_triggerler.sql`** → triggerları ekler
5. **`05_prosedurler_diger_tablolar.sql`** → CRUD yordamlarını ekler
6. **`06_ozel_sorgular.sql`** → rapor yordamlarını ekler

### <b>🔌 Program Veritabanına Nasıl Bağlanır?</b>
`App.config` içindeki bağlantı satırı ile bağlanır:

```text
Data Source=MSI;
Initial Catalog=RestoranOtomasyon;
Integrated Security=True;
TrustServerCertificate=True
```

Yani program bilgisayardaki SQL Server'a gider, `RestoranOtomasyon` veritabanını açar, Windows hesabıyla giriş yapar.

> **📌 Önemli Kural:** Ekran, veritabanına düz SQL yazarak gitmez. Her işlem stored procedure ile yapılır. C# tarafında `CommandType.StoredProcedure` seçilir. Query yazılmaz.

---

## <b>3. PROGRAM AÇILINCA NE OLUR? 🚀</b>

`Program.cs` ilk çalışan dosyadır.

1. **Giriş Ekranı:** Önce giriş ekranı açılır. Dosyası `FormGiris.cs`
2. **Personel Listesi:** Çalışan listesi `sp_CalisanRead` ile gelir
3. **Kimlik Seçimi:** Şifre yoktur. Listeden kişi seçilir
4. **Ana Ekran:** Giriş yapılınca `FormAna` açılır
5. **Çıkış:** Çıkış yapılırsa tekrar giriş ekranına dönülür

### <b>👤 Rol Bazlı Menü Yetkileri</b>
Girişteki kişi menüyü belirler:

* **👑 Müdür** → bütün ekranlar
* **👨‍🍳 Şef** → gösterge paneli ve ürünler
* **💵 Kasiyer** → panel, siparişler, ödemeler
* **🍽️ Garson** → masalar ve siparişler

**Örnek Kişiler:**
* Sümeyye Koçyiğit *(Müdür)*
* Şerife Turhan *(Şef)*
* Sümeyra Koçyiğit *(Kasiyer)*
* Hasan Öztürk *(Garson)*
* Zeynep Arslan *(Garson)*

---

## <b>4. EKRANLAR NE İŞE YARAR, NEYE BAĞLIDIR? 🧭</b>

Ana pencere `FormAna.cs` dosyasındadır. Soldaki menüden sayfalar açılır.

* **📊 Gösterge Paneli · `SayfaPanel.cs`**
  * **Görev:** Restoranın özetini gösterir. Ciro, sipariş sayısı, dolu masa, kritik stok burada durur.
  * **Bağlı Olduğu Yordamlar:** `sp_MasaRead`, `sp_SiparisRead`, `sp_OdemeRead`, `sp_UrunRead`

* **🪑 Masalar · `SayfaMasalar.cs`**
  * **Görev:** Masaları kart olarak gösterir. Boş masadan sipariş açılır.
  * **Okuma:** `sp_MasaRead`, `sp_SiparisRead`
  * **Yazma:** `sp_MasaCreate`, `sp_MasaUpdate`, `sp_MasaDelete`

* **🧾 Siparişler · `SayfaSiparisler.cs`**
  * **Görev:** Sipariş listesi ve siparişin içindeki ürünler burada durur. Ürün ekleme, adet güncelleme, satır silme, iptal, silme yapılır.
  * **Okuma:** `sp_SiparisRead`, `sp_SiparisDetayRead`, `sp_UrunRead`
  * **Yazma:** `sp_SiparisDetayCreate`, `sp_SiparisDetayUpdate`, `sp_SiparisDetayDelete`, `sp_SiparisCancel`, `sp_SiparisDelete`

* **🆕 Yeni Sipariş · `FormSiparisYeni.cs`**
  * **Görev:** Boş masa, garson ve isteğe bağlı müşteri seçilir.
  * **Bağlı Olduğu Yordam:** `sp_SiparisCreate`

* **💳 Ödeme Alma · `FormOdemeAl.cs`**
  * **Görev:** Açık siparişin hesabı nakit veya kart ile alınır.
  * **Bağlı Olduğu Yordam:** `sp_OdemeCreate`

* **💰 Ödemeler · `SayfaOdemeler.cs`**
  * **Görev:** Alınan ödemeler listelenir. Tür değiştirilir veya ödeme silinir.
  * **Okuma:** `sp_OdemeRead`
  * **Yazma:** `sp_OdemeUpdate`, `sp_OdemeDelete`

* **🖨️ Fiş · `Fis.cs`**
  * **Görev:** Hesap fişi Sevgiden Tatlar başlığıyla açılır. Termal veya A4 seçilir, yazdırılır.
  * **Bağlı Olduğu Yordamlar:** `sp_SiparisRead`, `sp_SiparisDetayRead`, `sp_OdemeRead`

* **📈 Raporlar · `SayfaRaporlar.cs`**
  * **Görev:** Özel sorguların sonucu kart olarak görünür. Ürün değişiklik geçmişi de burada listelenir.
  * **Bağlı Olduğu Yordamlar:** `sp_EnPahaliUrun`, `sp_EnCokSatanUrun`, `sp_EnCokHarcayanMusteri`, `sp_EnCokUrunSatinAlanMusteri`, `sp_UrunRead`, `sp_UrunLogRead`

### <b>🛠️ Yönetim Pencereleri</b>
Bunlar ana menüden ayrı pencere olarak açılır. **TableAdapter** kullanırlar; TableAdapter da stored procedure çağırır:

* **🍕 Ürünler (`Form1`)** → `sp_UrunCreate` / `Read` / `Update` / `Delete`
* **📂 Kategoriler (`Form2`)** → `sp_KategoriCreate` / `Read` / `Update` / `Delete`
* **👥 Müşteriler (`Form3`)** → `sp_MusteriCreate` / `Read` / `Update` / `Delete`
* **👔 Çalışanlar (`Form4`)** → `sp_CalisanCreate` / `Read` / `Update` / `Delete`

### <b>🧠 Ortak Veri Dosyası · `Veri.cs`</b>
Yeni ekranlar veritabanına bu dosyadan gider. Okuma `Veri.Tablo` ile, yazma `Veri.Calistir` ile yapılır. Hepsi stored procedure çalıştırır.

---

## <b>5. VERİTABANINDA NE NEYE BAĞLIDIR? 🔗</b>

Veritabanında **9 tablo** var. Hiçbiri tek başına kopuk durmuyor. Bağlantıyı yabancı anahtar, yani **FOREIGN KEY** yapıyor.

* **📂 `Kategoriler`**
  * Ürün grupları burada durur. Örnek: Çorbalar, Izgaralar.
  * Bu tablo başka tabloya bağlı değildir. `Urunler` bu tabloya bağlanır.

* **🍕 `Urunler` → `Kategoriler`**
  * Her ürün bir kategoriye aittir.
  * **Bağlantı:** `Urunler.KategoriID = Kategoriler.KategoriID` (`FK_Urunler_Kategoriler`)

* **🪑 `Masalar`**
  * Masa numarası, kapasite ve boş/dolu durumu burada durur. `Siparisler` bu tabloya bağlanır.

* **👥 `Musteriler`**
  * Müşteri adı ve telefonu burada durur. `Siparisler` bu tabloya bağlanır.
  * Müşteri seçilmezse sipariş misafir olur, `MusteriID` boş kalır.

* **👔 `Calisanlar`**
  * Personel ve görevi burada durur. Siparişi alan garson bu tablodan gelir. `Siparisler` bu tabloya bağlanır.

* **🧾 `Siparisler` → `Masalar`, `Musteriler`, `Calisanlar`**
  * Siparişin başlığıdır. Hangi masa, hangi müşteri, hangi garson, tutar ve durum burada durur.
  * **Bağlantılar:**
    * `Siparisler.MasaID = Masalar.MasaID` (`FK_Siparisler_Masalar`)
    * `Siparisler.MusteriID = Musteriler.MusteriID` (`FK_Siparisler_Musteriler`)
    * `Siparisler.CalisanID = Calisanlar.CalisanID` (`FK_Siparisler_Calisanlar`)
  * **Durumlar:** `Açık` / `Ödendi` / `İptal`

* **📋 `SiparisDetay` → `Siparisler`, `Urunler`**
  * Siparişin içindeki ürün satırlarıdır. Hangi siparişe hangi üründen kaç adet gittiği burada durur.
  * **Bağlantılar:**
    * `SiparisDetay.SiparisID = Siparisler.SiparisID` (`FK_SiparisDetay_Siparisler`)
    * `SiparisDetay.UrunID = Urunler.UrunID` (`FK_SiparisDetay_Urunler`)

* **💳 `Odemeler` → `Siparisler`**
  * Tahsilat kaydıdır. Nakit veya kart olur.
  * **Bağlantı:** `Odemeler.SiparisID = Siparisler.SiparisID` (`FK_Odemeler_Siparisler`)

* **📝 `UrunLog` → `Urunler`**
  * Ürün fiyatı değişince veya ürün silinince geçmiş burada durur.
  * **Bağlantı:** `UrunLog.UrunID = Urunler.UrunID` (`FK_UrunLog_Urunler`)
  * Ürün silinince log silinmez; `UrunID` boşalır, ürün adı logda kalır.

### <b>🔁 Kısaca İlişki Zinciri</b>

```text
Kategoriler
    └── Urunler
            ├── SiparisDetay ── Siparisler ── Masalar
            │                      ├── Musteriler
            │                      ├── Calisanlar
            │                      └── Odemeler
            └── UrunLog
```

---

## <b>6. BİR SİPARİŞ BAŞTAN SONA NASIL İLERLER? 🛒</b>

1. **Giriş:** Garson giriş yapar 👤
2. **Sipariş Açma:** Boş masa seçilir, sipariş açılır 🪑
   * `sp_SiparisCreate` çalışır
   * Sipariş **Açık** olur
   * Trigger masayı **Dolu** yapar
3. **Ürün Ekleme:** Siparişe ürün eklenir 🍕
   * `sp_SiparisDetayCreate` çalışır
   * Trigger stoğu düşürür
   * Trigger sipariş toplamını günceller
4. **Tahsilat:** Hesap alınır 💳
   * `sp_OdemeCreate` çalışır
   * Trigger siparişi **Ödendi** yapar
   * Başka açık sipariş yoksa masa **Boş** olur
5. **Fiş:** İstenirse fiş yazdırılır 🖨️
6. **Analiz:** Raporlar yeni satışa göre güncellenir 📈

> **Not:** Sipariş iptal edilirse stok geri gelir. Ödeme silinirse sipariş yeniden **Açık** olur, masa **Dolu** olur.

---

## <b>7. TRIGGER VE INDEX NE İŞE YARAR? ⚙️</b>

### <b>🔔 Triggerlar (Otomatik Tetikleyiciler)</b>
Trigger, bir işlem olunca SQL Server'ın kendiliğinden çalıştırdığı koddur. Biz ekrandan ayrıca *"stoğu düş"* demeyiz; trigger bunu yapar:

* **`trg_Urunler_Log`:** Ürün fiyatı değişince `UrunLog` tablosuna *Fiyat Değişti* yazar.
* **`trg_Urunler_LogSil`:** Ürün silinmeden önce `UrunLog` tablosuna *Silindi* yazar, sonra ürünü siler.
* **`trg_SiparisDetay_StokToplam`:** Siparişe ürün eklenince, adet değişince veya satır silinince stoğu ve sipariş toplamını günceller. Ödenmiş veya iptal siparişe ürün eklenmesini engeller.
* **`trg_Siparisler_Takip`:** Sipariş açılınca masayı **Dolu** yapar. Sipariş iptal olunca stoğu iade eder. Başka açık sipariş yoksa masayı **Boş** yapar.
* **`trg_Odemeler_Kapat`:** Ödeme alınınca siparişi **Ödendi** yapar. Ödeme tutarı sipariş toplamına eşit değilse işlemi geri alır.

### <b>⚡ Indexler</b>
Index, aramayı hızlandıran yapıdır. Örneğin masaya göre sipariş aramak veya tarihe göre ödeme bakmak için kullanılır. Projede **9 index** vardır (`sql\03_index.sql`).

---

## <b>8. RAPORLAR NEREDEN GELİR? 📊</b>

Raporlar ekranı hazır SQL sonucu göstermez. Her kart bir stored procedure çağırır:

* **🥇 En Pahalı Ürün:** `sp_EnPahaliUrun` *(Örnek veride: Kuzu Pirzola, 450 TL)*
* **🔥 En Çok Satan Ürün:** `sp_EnCokSatanUrun` *(Örnek veride: Adana Kebap)*
* **💸 En Çok Harcayan Müşteri:** `sp_EnCokHarcayanMusteri` *(Örnek veride: Mehmet Kaya)*
* **🛍️ En Çok Ürün Satın Alan Müşteri:** `sp_EnCokUrunSatinAlanMusteri` *(Örnek veride: Mehmet Kaya, 10 ürün)*

> **Not:** Bu dört sorgu yalnızca **ödenmiş** siparişlere bakar; iptal veya açık sipariş rapora girmez. En pahalı ürün ise menüdeki güncel fiyata bakar.

---

## <b>9. DOSYALAR BİRBİRİNE NASIL BAĞLI? 📁</b>

* **`sql` klasörü:** Veritabanını kurar. Program bu klasörü çalıştırmaz; SQL bir kez kurulduktan sonra program stored procedure çağırır.
* **`RestoranOtomasyonC` klasörü:** Görsel program burada durur.
* **`Program.cs`:** Uygulamayı başlatır. Önce giriş, sonra ana ekran.
* **`FormGiris.cs`:** Çalışan seçilir. Liste `sp_CalisanRead` ile gelir.
* **`FormAna.cs`:** Sol menü ve sayfalar burada yönetilir.
* **`SayfaPanel.cs`, `SayfaMasalar.cs`, `SayfaSiparisler.cs`, `SayfaOdemeler.cs`, `SayfaRaporlar.cs`:** Ana ekrandaki sayfalardır.
* **`Form1`, `Form2`, `Form3`, `Form4`:** Ürün, kategori, müşteri, çalışan pencereleridir.
* **`Veri.cs`:** C# ile SQL Server arasındaki köprüdür. Bağlantıyı `App.config`'den okur ve stored procedure çalıştırır.
* **`Fis.cs`:** Fiş önizleme ve yazdırmayı yapar.
* **`Tema.cs` ve `Kontroller.cs`:** Renk, buton, kart ve tablo görünümünü verir.
* **`RestoranDiyagram.png`:** Tabloların ilişki resmidir.
* **`README.md`:** Projeyi dışarıdan bakan birinin anlaması için yazılmış açıklamadır.
