# Sevgiden Tatlar · Restoran Otomasyonu

![C#](https://img.shields.io/badge/C%23-WinForms-512BD4?style=flat-square&logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?style=flat-square)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Stored%20Procedures-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-2022-5C2D91?style=flat-square&logo=visualstudio&logoColor=white)

**Sevgiden Tatlar Restoran Otomasyonu**, bir restoranın masa, sipariş, ödeme, stok, rapor ve fiş süreçlerini tek bir masaüstü uygulamasından yönetmesini sağlayan bir bitirme projesidir. C# Windows Forms ve SQL Server üzerinde geliştirilmiştir; tüm veritabanı işlemleri saklı yordamlar (stored procedure), tetikleyiciler (trigger) ve ilişkisel tablolar üzerinden yürütülür.

Uygulama, önceki Form1–Form4 ekranlarına dokunulmadan modern bir kabuk (Gösterge Paneli, Masalar, Siparişler, Ödemeler, Raporlar) ve **"Sevgiden Tatlar"** başlıklı fiş önizleme/yazdırma sistemiyle genişletilmiştir.

---

## İçindekiler

- [Ekran Görüntüleri](#ekran-görüntüleri)
- [Özellikler](#özellikler)
- [Mimari ve Teknolojiler](#mimari-ve-teknolojiler)
- [Veritabanı Tasarımı](#veritabanı-tasarımı)
- [Kurulum](#kurulum)
- [Kullanım Akışı](#kullanım-akışı)
- [Fiş Önizleme ve Yazdırma](#fiş-önizleme-ve-yazdırma)
- [İş Kuralları ve Hata Mesajları](#iş-kuralları-ve-hata-mesajları)
- [Proje Yapısı](#proje-yapısı)
- [Test ve Doğrulama](#test-ve-doğrulama)
- [Notlar](#notlar)

---

## Ekran Görüntüleri

### Gösterge Paneli

Anlık ciro, sipariş, doluluk ve kritik stok özetini tek ekranda gösterir.

![Gösterge Paneli](ekran-goruntuleri/01-gosterge-paneli.png)

### Masalar

Masa planı kart görünümüyle listelenir; masanın dolu/boş durumu açık siparişinin olup olmamasından türetilir.

![Masalar](ekran-goruntuleri/02-masalar.png)

### Siparişler

Sipariş listesi, filtreler, sipariş detayı, ürün ekleme ve ödeme/iptal/silme işlemleri tek sayfada yapılır.

![Siparişler](ekran-goruntuleri/03-siparisler.png)

### Ödemeler

Tahsilat kayıtları, ödeme türü dağılımı, ödeme türü değiştirme, ödeme silme ve fişe erişim bu ekrandadır.

![Ödemeler](ekran-goruntuleri/04-odemeler.png)

### Raporlar

Dört özel sorgu sonucu ve ürün fiyat/değişiklik geçmişi (UrunLog) görüntülenir.

![Raporlar](ekran-goruntuleri/05-raporlar.png)

### Fiş Önizleme

Fiş, başlığında **"Sevgiden Tatlar"** yazacak şekilde 80 mm termal rulo veya A4 sayfa düzeninde önizlenir, yazdırılabilir ya da PDF olarak kaydedilebilir.

**80 mm Termal Fiş**

![Termal Fiş Önizleme](ekran-goruntuleri/06-fis-termal.png)

**A4 Fiş**

![A4 Fiş Önizleme](ekran-goruntuleri/07-fis-a4.png)

---

## Özellikler

### Modern kabuk ve gösterge paneli

- Koyu lacivert kenar çubuğu, amber vurgu rengi ve kart tabanlı modern arayüz.
- **Gösterge Paneli**: Toplam Ciro, Siparişler, Dolu Masalar ve Kritik Stok kartları; son 30 günün ciro grafiği; Nakit/Kart ödeme dağılımı halka grafiği; son siparişler tablosu; kritik stok listesi.
- Açılışta giriş ekranı vardır. Çalışan listesi `sp_CalisanRead` ile gelir; şifre istenmez. Seçilen göreve göre menü açılır.

### Masalar

- Masalar kart planı olarak listelenir; kapasite, durum ve güncel açık sipariş bilgisi görünür.
- Yeni masa ekleme, masa numarası/kapasite güncelleme ve masa silme işlemleri onaylı pencerelerle yapılır.
- "Sipariş Aç" butonu boş masa için yeni sipariş oluşturur; dolu masada siparişe yönlendirir.
- Masa durumu elle yönetilmez; açık sipariş varlığından otomatik türetilir.

### Siparişler

- **Tümü / Açık / Ödendi / İptal** filtre çipleri ve masa, müşteri, garson, sipariş numarasına göre arama.
- Sol tarafta sipariş listesi; sağ tarafta seçili siparişin detayı, ürün ekleme alanı ve işlem butonları bulunur.
- Ürün ekleme, adet güncelleme ve satır silme işlemleri stok ve sipariş toplamını otomatik günceller.
- Düzenleme butonları yalnızca **Açık** siparişlerde aktiftir; **Fiş** butonu her durumda kullanılabilir.
- Ödeme alma, siparişi iptal etme ve açık siparişi silme işlemleri buradan yapılır.

### Ödemeler

- Toplam Tahsilat, Nakit Tahsilat, Kart Tahsilat ve Ödeme Adedi kartları; ödeme türüne ve siparişe göre filtreleme/arama.
- Ödeme türünü Nakit ↔ Kart olarak değiştirme ve ödemeyi silme işlemleri onay ister.
- Ödeme silindiğinde ilgili sipariş tekrar **Açık** duruma, masa **Dolu** duruma döner.

### Raporlar

- Dört özel sorgu kartı:
  - **En Pahalı Ürün**
  - **En Çok Satan Ürün**
  - **En Çok Harcayan Müşteri**
  - **En Çok Ürün Satın Alan Müşteri**
- **Ürün Değişiklik Geçmişi**: Fiyat değişince `trg_Urunler_Log`, ürün silinince `trg_Urunler_LogSil` tarafından `UrunLog` tablosuna yazılan kayıtlar; ürüne göre filtrelenebilir.

### Fiş

- Fiş başlığı **"Sevgiden Tatlar"**; fiş numarası (`ST-000005`), tarih, masa, garson, müşteri, ödeme bilgisi, ürün kalemleri, toplam ve teşekkür notu içerir.
- **80 mm Termal Fiş** ve **A4 Kâğıt** olmak üzere iki boyut seçeneği.
- Termal fiş tek parça dikey rulo hâlinde uzar; A4 fiş sayfalara bölünür ve sayfalar arasında gezinilebilir.
- "Yazdır / PDF" butonu yazıcı seçim penceresini açar; gerçek yazıcıya yazdırılabilir veya **Microsoft Print to PDF** ile PDF üretilebilir.

### Mevcut modüller

- Önceki **Form1 (Ürün Yönetimi), Form2 (Kategoriler), Form3 (Müşteriler), Form4 (Çalışanlar)** ekranlarının tasarımına ve koduna dokunulmamıştır.
- Bu ekranlara kenar çubuğundaki **Yönetim** menüsünden ulaşılır ve modal pencere olarak açılır.
- Mevcut formlar `RestoranDataSet` (typed DataSet + TableAdapter) kullanmaya devam eder; veritabanı sıralamaları saklı yordamlardan geldiği için liste sıraları güncel kurallarla uyumludur.

---

## Mimari ve Teknolojiler

| Katman / Bileşen | Kullanılan Yaklaşım |
| --- | --- |
| Arayüz | C# Windows Forms (.NET Framework 4.7.2), kod ile oluşturulan modern kontroller (`Tema.cs`, `Kontroller.cs`) |
| Kabuk ve sayfalar | `FormAna` (kenar çubuğu + üst başlık + sayfa alanı), `SayfaBase` tabanlı UserControl sayfalar |
| Veri erişimi (yeni modüller) | ADO.NET + yalnızca saklı yordamlar (`Veri.cs`: `Tablo`, `Deger`, `Calistir`; yazma işlemleri `Islemler` sarmalayıcıları) |
| Veri erişimi (Form1–4) | Mevcut `RestoranDataSet` / TableAdapter yapısı korunmuştur |
| Veritabanı | SQL Server; 9 uygulama tablosu, 38 saklı yordam, 5 tetikleyici, 9 index, 8 yabancı anahtar |
| Grafikler | Özel çizim (`GrafikCubuk` sütun grafiği, `GrafikHalka` halka grafiği) |
| Fiş | mm tabanlı yerleşim (`FisYerlesim`), özel önizleme kontrolü (`FisOnizlemeKontrol`), `PrintDocument` tabanlı yazdırma (`FisYazdirici`) |

Yeni modüllerde satır içi (inline) SQL kullanılmaz; tüm okuma ve yazma işlemleri saklı yordam çağrılarıyla yapılır.

---

## Veritabanı Tasarımı

Veritabanı adı **`RestoranOtomasyon`**'dır. İlişkisel şema `RestoranDiyagram.png` dosyasında gösterilmektedir.

### Tablolar

| Tablo | Görevi | Öne Çıkan Alanlar / İlişkiler |
| --- | --- | --- |
| `Kategoriler` | Ürün kategorileri | `KategoriID` (PK), `KategoriAdi` (UNIQUE), `Aciklama`, `Aktif` |
| `Urunler` | Menüdeki ürünler | `UrunID` (PK), `KategoriID` (FK → Kategoriler), `UrunAdi`, `Fiyat`, `Stok` |
| `Masalar` | Restoran masaları | `MasaID` (PK), `MasaNo` (UNIQUE), `Kapasite`, `Durum` (`Boş` / `Dolu`) |
| `Musteriler` | Müşteri kayıtları | `MusteriID` (PK), `Ad`, `Soyad`, `Telefon` |
| `Calisanlar` | Personel kayıtları | `CalisanID` (PK), `Ad`, `Soyad`, `Gorev` (siparişlerde `Garson` görevi aranır) |
| `Siparisler` | Sipariş başlıkları | `SiparisID` (PK), `MasaID` (FK), `MusteriID` (FK, boş olabilir = Misafir), `CalisanID` (FK), `Tarih`, `ToplamTutar`, `Durum` (`Açık` / `Ödendi` / `İptal`) |
| `SiparisDetay` | Sipariş kalemleri | `DetayID` (PK), `SiparisID` (FK), `UrunID` (FK), `Adet`, `BirimFiyat`, `SatirTutar` |
| `Odemeler` | Tahsilat kayıtları | `OdemeID` (PK), `SiparisID` (FK), `OdemeTuru` (`Nakit` / `Kart`), `Tutar`, `OdemeTarihi` |
| `UrunLog` | Ürün fiyat/değişiklik geçmişi | `LogID` (PK), `UrunID` (FK → Urunler, ürün silinince boşalır), `UrunAdi`, `Islem` (`Fiyat Değişti` / `Silindi`), `EskiFiyat`, `YeniFiyat`, `IslemTarihi` |

> `sysdiagrams` tablosu SQL Server diyagram desteği için otomatik oluşturulur; uygulama verisi tutmaz.

### Tetikleyiciler

| Tetikleyici | İşlevi |
| --- | --- |
| `trg_Urunler_Log` | `Urunler` tablosunda fiyat değişince `UrunLog` tablosuna geçmiş kaydı ekler. |
| `trg_Urunler_LogSil` | Ürün silinmeden önce `UrunLog` tablosuna `Silindi` kaydı yazar, ardından ürünü siler. |
| `trg_SiparisDetay_StokToplam` | Sipariş detayı eklendiğinde/güncellendiğinde/silindiğinde ürün stoğunu ve siparişin `ToplamTutar` alanını günceller; ödenmiş veya iptal edilmiş siparişlerde değişikliği engeller. |
| `trg_Siparisler_Takip` | Sipariş iptal edildiğinde/silindiğinde stok iadelerini ve masa durumunu yönetir. |
| `trg_Odemeler_Kapat` | Ödeme eklendiğinde ilgili siparişi `Ödendi` durumuna getirir ve masayı `Boş` yapar. |

### Saklı yordamlar

Toplam **38** kullanıcı saklı yordamı bulunur:

- **34 CRUD ve işlem yordamı** (`05_prosedurler_diger_tablolar.sql`): Kategori, Ürün, Masa, Müşteri, Çalışan, Sipariş, Sipariş Detay ve Ödeme tabloları için Create / Read / Update / Delete yordamları; ayrıca `sp_SiparisCancel` ve `sp_UrunLogRead`.
- **4 özel sorgu** (`06_ozel_sorgular.sql`):
  - `sp_EnPahaliUrun`
  - `sp_EnCokSatanUrun`
  - `sp_EnCokHarcayanMusteri`
  - `sp_EnCokUrunSatinAlanMusteri`

### Sıralama kuralı

Liste döndüren tüm `Read` yordamları kayıtları **ID'ye göre küçükten büyüğe** sıralar (masalar, doğal sırası olan `MasaNo`'ya göre listelenir):

- `sp_SiparisRead` → `ORDER BY s.SiparisID`
- `sp_OdemeRead` → `ORDER BY o.OdemeID`
- `sp_UrunLogRead` → `ORDER BY LogID`
- `sp_UrunRead`, `sp_KategoriRead`, `sp_MusteriRead`, `sp_CalisanRead` → ilgili `...ID`
- `sp_SiparisDetayRead` → `ORDER BY sd.DetayID`
- `sp_MasaRead` → `ORDER BY MasaNo`

Yeni ekranlardaki tablo görünümleri de aynı kuralı izler (`SiparisID ASC`, `OdemeID ASC`). Gösterge Panelindeki **Son Siparişler** kartı önce en yeni 6 siparişi seçer, ardından bu 6 kaydı ID'ye göre küçükten büyüğe listeler.

---

## Kurulum

### Gereksinimler

- Windows 10 / 11
- Visual Studio 2022 (**.NET masaüstü geliştirme** iş yükü) veya MSBuild
- .NET Framework 4.7.2 Geliştirici Paketi
- SQL Server (Express, Developer veya Standard) ve tercihen SQL Server Management Studio (SSMS)
- Ek NuGet paketi gerekmez.

### 1. Veritabanını oluşturma

SQL Server'a bağlanıp aşağıdaki scriptleri **bu sırayla** çalıştırın (SSMS'de açıp Execute veya `sqlcmd`):

| Sıra | Dosya | İçerik |
| --- | --- | --- |
| 1 | `sql/01_tablolar.sql` | `RestoranOtomasyon` veritabanını ve 9 uygulama tablosunu oluşturur. |
| 2 | `sql/02_ornek_veriler.sql` | Kategori, ürün, masa, müşteri, çalışan, sipariş ve ödeme örnek verilerini ekler. |
| 3 | `sql/03_index.sql` | 9 performans index'ini oluşturur. |
| 4 | `sql/04_triggerler.sql` | 5 tetikleyiciyi oluşturur. |
| 5 | `sql/05_prosedurler_diger_tablolar.sql` | 34 saklı yordamı oluşturur. |
| 6 | `sql/06_ozel_sorgular.sql` | 4 özel rapor sorgusunu oluşturur. |

`sqlcmd` ile örnek kullanım (proje klasöründeyken):

```bat
sqlcmd -S MSI -E -f 65001 -i sql\01_tablolar.sql
sqlcmd -S MSI -E -f 65001 -i sql\02_ornek_veriler.sql
sqlcmd -S MSI -E -f 65001 -i sql\03_index.sql
sqlcmd -S MSI -E -f 65001 -i sql\04_triggerler.sql
sqlcmd -S MSI -E -f 65001 -i sql\05_prosedurler_diger_tablolar.sql
sqlcmd -S MSI -E -f 65001 -i sql\06_ozel_sorgular.sql
```

Scriptler `CREATE OR ALTER` kullanır; SQL Server 2016 SP1 veya üzeri önerilir.

### 2. Bağlantı dizesi

`App.config` içindeki bağlantı dizesi varsayılan olarak şöyledir:

```xml
<add name="Restoran_Otomasyonu.Properties.Settings.RestoranOtomasyonConnectionString"
     connectionString="Data Source=MSI;Initial Catalog=RestoranOtomasyon;Integrated Security=True;TrustServerCertificate=True"
     providerName="System.Data.SqlClient" />
```

SQL Server örnek adınız farklıysa yalnızca `Data Source` değerini değiştirin (örnek: `.\SQLEXPRESS`, `(localdb)\MSSQLLocalDB` veya sunucu adınız). Hem yeni modüller hem de `RestoranDataSet` aynı bağlantı ayarını kullanır.

### 3. Çalıştırma

1. Visual Studio'da `Restoran Otomasyonu.sln` çözüm dosyasını açın.
2. Yapılandırmayı **Debug | Any CPU** seçin.
3. **F5** ile çalıştırın; uygulama doğrudan Gösterge Paneli ile açılır.

Visual Studio açıkken dosyalar dışarıdan güncellendiyse çözümü yeniden yüklemeniz (Reload) gerekebilir.

Komut satırından derleme:

```bat
MSBuild "Restoran Otomasyonu.csproj" /t:Build /p:Configuration=Debug
```

---

## Kullanım Akışı

1. **Sipariş açma**: Masalar ekranında boş bir masadaki **Sipariş Aç** butonuna basın (veya Siparişler ekranında **Yeni Sipariş**). Açılan pencerede masa, garson ve isteğe bağlı müşteri (boş bırakılırsa Misafir) seçilir.
2. **Ürün ekleme**: Siparişler ekranında siparişi seçin, sağ üstteki listeden ürün ve adet belirleyip **Ekle**'ye basın. Seçili detay satırında **Adet Güncelle** veya **Satır Sil** kullanılabilir.
3. **Ödeme alma**: Siparişler ekranındaki **Ödeme Al** veya Ödemeler ekranındaki **Ödeme Al** butonu ile açık sipariş seçilip Nakit/Kart ödeme alınır. Ödeme sonrası sipariş `Ödendi`, masa `Boş` olur.
4. **Fiş**: Seçili siparişte **Fiş** butonuna basın. Fiş önizleme penceresinde 80 mm termal veya A4 düzeni seçilip **Yazdır / PDF** ile çıktı alınır.
5. **Ödeme düzeltmeleri**: Ödemeler ekranında seçili ödemenin türü değiştirilebilir veya ödeme silinebilir. Ödeme silinirse sipariş `Açık`, masa `Dolu` durumuna geri döner.
6. **İptal / silme**: Yalnızca `Açık` siparişler iptal edilebilir veya silinebilir; iptal edilen siparişler listede `İptal` durumuyla kalır, silinen açık siparişin detayları ve stok etkileri temizlenir.
7. **Raporlar**: Raporlar ekranında dört özel sorgu kartı ve Ürün Değişiklik Geçmişi görüntülenir; geçmiş ürüne göre filtrelenebilir.
8. **Yönetim**: Kenar çubuğundaki Ürünler, Kategoriler, Müşteriler ve Çalışanlar seçenekleri mevcut Form1–Form4 pencerelerini modal olarak açar.

### Durum kuralları

- Bir masada yalnızca bir açık sipariş bulunabilir; dolu masaya yeni sipariş açılamaz.
- `Ödendi` veya `İptal` durumundaki siparişlerin içeriği (detay ekleme/güncelleme/silme) değiştirilemez.
- Sipariş detayındaki ürün adedi mevcut stoktan fazla olamaz.
- Aynı siparişe ödeme alındıktan sonra (sipariş `Ödendi` olduğunda) ikinci bir ödeme kaydı oluşturulamaz; ödeme tutarı sipariş toplamına eşit olmalıdır.
- Siparişi bulunan masa veya çalışan silinemez.

---

## Fiş Önizleme ve Yazdırma

Fiş ekranı (`FormFis`, `Fis.cs` içinde) üç katmandan oluşur:

1. **Veri hazırlama (`FisBilgi`)**: Sipariş, detaylar ve ödeme bilgisi yalnızca mevcut saklı yordamlarla okunur:
   - `sp_SiparisRead`
   - `sp_SiparisDetayRead`
   - `sp_OdemeRead`

   Fiş için yeni bir tablo, yordam veya SQL değişikliği gerekmez.

2. **Yerleşim (`FisYerlesim`)**: İçerik milimetre cinsinden hesaplanır.
   - **Termal 80 mm**: 80 mm genişlikte tek parça dikey rulo; içerik uzunluğuna göre yükseklik artar (örnek kısa fiş 80 × 148 mm, uzun test fişi tek sayfada 80 × 568 mm).
   - **A4 210 × 297 mm**: Sayfa kenar boşluklarına ve üst/alt bilgi alanlarına göre satırlar yerleştirilir; içerik bir sayfaya sığmazsa otomatik olarak sonraki sayfalara bölünür ve her sayfada "Sayfa X / Y" bilgisi yer alır.

3. **Önizleme ve yazdırma**:
   - `FisOnizlemeKontrol` termal fişi genişliğe sığdırıp dikey kaydırma sunar; A4 fişi sayfaya sığdırır ve Önceki/Sonraki sayfa gezinmesi sağlar.
   - `FisYazdirici`, `PrintDocument` ile termal fiş için 80 mm × (içerik yüksekliği + 2 mm), A4 için 210 × 297 mm kâğıt boyutu tanımlar ve yazdırma öncesi `PrintDialog` gösterir.
   - **PDF çıktısı**: Yazdırma penceresinde yazıcı olarak **Microsoft Print to PDF** seçilip dosya adı verilir.

> **Termal fiş ve PDF notu:** Microsoft Print to PDF sanal yazıcısı özel 80 mm kâğıt boyutunu desteklemediğinden, termal fişin PDF çıktısı A4 sayfanın sol üstünde 80 mm genişliğinde bir sütun olarak görünür. Gerçek bir termal (yazarkasa) yazıcıda 80 mm rulo ve özel kâğıt boyutu kullanılır.

---

## İş Kuralları ve Hata Mesajları

Veritabanı hataları kullanıcıya Türkçe ve anlaşılır mesajlarla iletilir (`Veri.KullaniciMesaji`):

| Durum | Kullanıcıya Gösterilen Mesaj |
| --- | --- |
| Garson olmayan çalışana sipariş atanması (50005) | Siparişi yalnızca görevi 'Garson' olan çalışan alabilir. |
| Ödenmiş/iptal siparişte içerik değişikliği (50006) | Ödenmiş veya iptal edilmiş siparişin içeriği değiştirilemez. |
| Ödeme tutarı uyuşmazlığı / açık olmayan sipariş (50009) | Ödeme tutarı sipariş toplamına eşit olmalı ve sipariş açık olmalıdır. |
| Siparişi olan masayı silme (50011) | Siparişi bulunan masa silinemez. |
| Siparişi olan çalışanı silme (50012) | Siparişi bulunan çalışan silinemez. |
| Kayıt bulunamadı (50013 / 50016 / 50017) | İlgili kayıt bulunamadı; listeyi yenileyip tekrar deneyiniz. |
| Yalnızca açık siparişte işlem (50014 / 50015) | Bu işlem yalnızca açık siparişler için yapılabilir / Yalnızca açık siparişler silinebilir. |
| Mükerrer masa numarası | Bu masa numarası zaten kayıtlı. Farklı bir masa numarası giriniz. |
| Mükerrer kategori adı | Bu kategori adı zaten kayıtlı. Farklı bir ad giriniz. |
| Yetersiz stok | Yeterli stok yok. Sipariş adedi mevcut stoktan fazla olamaz. |

---

## Proje Yapısı

| Dosya / Klasör | Açıklama |
| --- | --- |
| `Program.cs` | Uygulama giriş noktası; `FormAna` kabuğunu başlatır. |
| `FormAna.cs` | Kenar çubuğu, üst başlık, sayfa yönetimi; yeni sipariş/ödeme/fiş akışlarını açar. |
| `SayfaBase.cs` | Sayfalar için ortak taban sınıf (`Yenile`, başlık, sayfa anahtarı). |
| `SayfaPanel.cs` | Gösterge Paneli: KPI kartları, grafikler, son siparişler, kritik stok. |
| `SayfaMasalar.cs` | Masalar kart planı ve masa işlemleri. |
| `SayfaSiparisler.cs` | Sipariş listesi, detay, ürün ekleme/güncelleme/silme, ödeme/iptal/silme/fiş. |
| `SayfaOdemeler.cs` | Ödeme listesi, özet kartları, tür değiştirme, silme, fiş. |
| `SayfaRaporlar.cs` | Özel sorgu kartları ve Ürün Değişiklik Geçmişi. |
| `FormMasaDuzenle.cs` | Masa ekleme/düzenleme modal penceresi. |
| `FormSiparisYeni.cs` | Yeni sipariş açma modal penceresi (boş masalar, garsonlar, müşteriler). |
| `FormAdetDuzenle.cs` | Sipariş detayındaki ürün adedini güncelleme penceresi. |
| `FormOdemeAl.cs` | Açık sipariş için Nakit/Kart ödeme alma penceresi. |
| `Fis.cs` | Fiş verisi, mm tabanlı yerleşim, önizleme kontrolü, yazdırıcı ve `FormFis` penceresi. |
| `Tema.cs` | Renk paleti, yazı tipleri, DataGridView biçimlendirme, durum etiketi çizimi. |
| `Kontroller.cs` | Özel buton, kart, KPI kartı, rapor kartı, grafikler, arama kutusu, boyut seçeneği gibi kontroller. |
| `Veri.cs` | Saklı yordam çağrıları (`Veri`) ve yazma işlemi sarmalayıcıları (`Islemler`). |
| `Form1.cs` – `Form4.cs` ve `.Designer.cs` / `.resx` | Mevcut Ürün, Kategori, Müşteri, Çalışan yönetim ekranları (değiştirilmedi). |
| `RestoranDataSet.*` | Mevcut formların typed DataSet / TableAdapter tanımları. |
| `App.config` | Bağlantı dizesi ve çalışma zamanı ayarları. |
| `ekran-goruntuleri/` | README'de kullanılan ekran görüntüleri. |
| `sql/01_tablolar.sql`, `sql/02_ornek_veriler.sql` | Veritabanı ve örnek veri scriptleri. |
| `sql/03_index.sql`, `sql/04_triggerler.sql`, `sql/05_prosedurler_diger_tablolar.sql`, `sql/06_ozel_sorgular.sql` | Index, trigger, saklı yordam ve özel sorgu scriptleri. |
| `RestoranDiyagram.png` | Veritabanı ilişki diyagramı. |

> `bin/`, `obj/` ve `.vs/` klasörleri derleme/IDE çıktılarıdır; sürüm kontrolüne dahil edilmez.

---

## Test ve Doğrulama

Geliştirme sırasında yapılan doğrulamalar:

- **Derleme**: Visual Studio 2022 / MSBuild ile `Debug` yapılandırması uyarısız derlenir.
- **İşlevsel testler (41/41)**: Masa ekleme/güncelleme/silme ve mükerrer masa numarası kontrolü; sipariş açma ve masa durumu; ürün ekleme, adet güncelleme, satır silme ve stok/toplam tutar tutarlılığı; ödeme alma, tür değiştirme, ödeme silme ve sipariş/masa durumunun geri dönmesi; ödenmiş/iptal sipariş korumaları; sipariş iptali ve açık sipariş silme; yetersiz stok engeli; dört özel rapor sorgusu; fiyat değişiminde `UrunLog` tetikleyicisi.
- **Modal form testleri (18/18)**: `FormMasaDuzenle`, `FormAdetDuzenle`, `FormSiparisYeni` ve `FormOdemeAl` pencerelerinin veri yükleme, seçim ve kaydetme davranışları.
- **Fiş testleri**: Termal 80 mm tek parça; A4 tek sayfa; 45 satırlık uzun fişin A4'te 3 sayfaya bölünmesi ve sayfa gezinmesi; "Microsoft Print to PDF" ile termal, A4 tek sayfa ve A4 üç sayfalık PDF çıktılarının üretilip görsel olarak doğrulanması.
- Testlerden sonra veritabanı yedeği geri yüklenerek örnek verilerin temiz hâline dönülmüştür.

---

## Notlar

- Giriş ekranında çalışan seçilir. Şifre yoktur. Görev menüyü belirler: Müdür tüm ekranları, Şef panel ve ürünleri, Kasiyer panel/sipariş/ödeme, Garson masa ve siparişleri görür.
- Mevcut `Form1`–`Form4` ekranlarının tasarım ve kodlarına dokunulmamıştır.
- Yeni ekranlar tasarımcı (Designer) dosyası kullanmadan kod ile oluşturulur; bu sayede `.csproj` içinde yalnızca ilgili `.cs` dosyaları bulunur.
- Gösterge Panelindeki "Son 30 Gün Ciro" ve "Ödeme Dağılımı" grafikleri örnek veri tarihlerine göre doludur; yeni sipariş ve ödemeler eklendikçe güncel verileri yansıtır.
- Saklı yordam sıralamasıyla ilgili 20 Aralık 2026 güncellemesi `05_prosedurler_diger_tablolar.sql` dosyasına işlenmiştir. Mevcut bir veritabanında sıralamaları güncellemek için bu scripti yeniden çalıştırmak yeterlidir.

### 20 Aralık 2026 değişiklik özeti

- Modern koyu lacivert/amber arayüz ve `FormAna` kabuğu eklendi.
- Gösterge Paneli, Masalar, Siparişler, Ödemeler ve Raporlar modülleri geliştirildi.
- "Sevgiden Tatlar" başlıklı fiş önizleme ekranı; 80 mm termal ve A4 düzeni; yazdırma/PDF desteği eklendi.
- Sipariş, ödeme ve ürün log listeleri dahil tüm `Read` yordamları ID'ye göre küçükten büyüğe sıralanacak şekilde düzenlendi (masalar `MasaNo`'ya göre); Son Siparişler kartı en yeni 6 kaydı ID sırasıyla gösterir.
