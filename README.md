# 🏦 Kernel Bank — Banka Otomasyonu

> *Çekirdekten güvenli.*

Banka personelinin (gişe görevlisi ve yönetici) kullandığı, **müşteri, hesap ve para işlemlerini** yöneten bir masaüstü uygulaması.
Fırat Üniversitesi Yazılım Mühendisliği **Nesne Tabanlı Programlama** dersi dönem projesi olarak geliştirilmiştir.

---

## ✨ Özellikler

- **Personel girişi:** Kullanıcı adı ve şifre ile giriş, şifreyi göster/gizle, 3 hatalı denemede kilitlenme. Şifreler PBKDF2 + tuz ile hash'lenerek saklanır.
- **Rol tabanlı yetkilendirme:** Şube ve personel ekranlarını yalnızca **Yönetici** rolü görebilir.
- **Ana sayfa paneli:** Aktif müşteri, toplam TL mevduat, aktif hesap ve günlük işlem sayısı kartları; son 6 ayın işlem hacmi grafiği; son işlemler listesi.
- **Müşteri yönetimi:** Ekleme, listeleme, güncelleme, silme. TC kimlik no, yaş (18+), aylık gelir ve zorunlu alan kontrolleri.
- **Hesap yönetimi:** Vadesiz ve vadeli hesap açma, otomatik IBAN üretimi, TRY / USD / EUR para birimleri, hesap kapatma.
- **Para işlemleri:** Para yatırma, para çekme, banka içi havale (alıcı hesap aranabilir listeden seçilir) ve başka bankaya EFT (mod-97 algoritmasıyla IBAN doğrulama, işlem öncesi masraf onayı). Yetersiz bakiye, vade ve para birimi kuralları.
- **İşlem geçmişi:** Tüm hareketlerin tarih, tutar, hesap, karşı hesap ve işlemi yapan personel bilgisiyle listesi.
- **Şube ve personel yönetimi**
- **🛍️ Ürün kataloğu ve kural tabanlı ürün önerisi:** Kredi kartları, krediler, vadeli mevduat ve döviz hesabı bir katalogda tutulur. Her ürünün yaş, gelir ve bakiye şartları vardır. Müşterinin hangi ürünlere uygun olduğuna **kod karar verir**; böylece her karar açıklanabilir ve tekrarlanabilir.
- **🤖 Yapay zeka ile müşteri analizi:** Müşterinin hesap, işlem ve uygun ürün bilgileri yerel bir dil modeline gönderilir. Model; genel durum, dikkat çeken noktalar ve öneri içeren bir değerlendirme yazar. Model **yalnızca kural motorunun uygun bulduğu ürünleri** önerebilir, ürün uyduramaz.
- **📤 Dışa aktarma:** Müşteri, hesap, işlem ve personel listeleri Excel (.xlsx) ve PDF olarak kaydedilebilir.
- **Yumuşak silme:** İşlem geçmişi olan müşteri, hesap ve personel silinmez, pasife alınır. Pasif kayıtlar listede soluk görünür.

## 🛠️ Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil ve platform | C# · .NET 10 · Windows Forms |
| Geliştirme ortamı | Visual Studio 2026 |
| Arayüz | DevExpress WinForms 26.1 (AccordionControl, GridControl, ChartControl, LayoutControl, LookUpEdit) · WXI teması · Fluent UI ikonları |
| Veritabanı | SQL Server LocalDB |
| Veri erişimi | Entity Framework Core 10 (Code First, Migrations) |
| Yapay zeka | Ollama + `gemma4:e4b` modeli (yerel çalışır) |
| Sürüm kontrolü | Git · GitHub |

## 🧱 Mimari

Uygulama **katmanlı mimari** ile geliştirilmiştir. Her katman yalnızca altındaki katmanı tanır.

```
BankaOtomasyonu.UI         →  DevExpress ekranları (Giriş, Ana Pencere, Ana Sayfa, Müşteri, Hesap, İşlem, Şube, Personel, Analiz)
BankaOtomasyonu.BLL        →  İş kuralları ve servisler (IslemServisi, UrunOneriServisi, MusteriAnaliziServisi, OllamaServisi ...)
BankaOtomasyonu.DAL        →  Veri erişimi (BankaContext, IRepository<T>, Repository<T>, Migrations)
BankaOtomasyonu.Entities   →  Varlık sınıfları (Musteri, Hesap, VadeliHesap, Islem, Personel, Sube, Urun ...)
BankaOtomasyonu.KonsolTest →  İş mantığı testleri, örnek veri ve yönetici komutları
```

## 🗄️ Veritabanı

6 tablo ve aralarındaki ilişkiler: **Subeler, Musteriler, Hesaplar, Islemler, Personeller, Urunler**.
Vadesiz ve vadeli hesaplar tek tabloda tutulur ve `HesapTuru` sütunuyla ayrılır.
Ürün kataloğu migration ile hazır verilerle birlikte oluşturulur.

ER şeması ve tasarım kararları: [docs/veritabani-tasarimi.md](docs/veritabani-tasarimi.md)

## 🎓 Kullanılan OOP Kavramları

| Kavram | Nerede |
|---|---|
| Kapsülleme | `Musteri.TcKimlikNo`, `Musteri.AylikGelir`, `Sube.SubeKodu`, `Islem.Tutar` doğrulamalı özellikler; `Hesap.Bakiye` yalnızca `ParaYatir` / `ParaCek` ile değişir |
| Soyut sınıf | `Hesap` (abstract) |
| Kalıtım | `VadesizHesap : Hesap`, `VadeliHesap : Hesap`, `BankaContext : DbContext`, `KernelForm : XtraForm`, tüm ekranlar `: KernelForm` |
| Çok biçimlilik | `VadeliHesap.ParaCek` metodu `override` edilir (vade dolmadan para çekilemez); `h is VadeliHesap` tür kontrolü |
| Interface | `IRepository<T>`, `IYapayZekaServisi` |
| Bağımlılık enjeksiyonu | `MusteriAnaliziServisi` yapay zeka servisini `IYapayZekaServisi` olarak dışarıdan alır |
| Kompozisyon | `MusteriAnaliziServisi`, `UrunOneriServisi`'ni kullanır |
| Generic | `IRepository<T>`, `Repository<T>` |
| Statik sınıf | `Oturum`, `SifreHasher`, `IbanDogrulayici`, `Gorunum` |
| Koleksiyonlar | `List<T>`, LINQ sorguları |
| Enum | `Rol`, `ParaBirimi`, `IslemTuru`, `UrunKategorisi` |
| İstisna yönetimi | Servislerde ve ekranlarda `try / catch`, kullanıcıya anlaşılır hata mesajları |

## 🚀 Kurulum ve Çalıştırma

### ⚡ Hızlı Kurulum (Önerilen)

Uygulamayı derlemekle uğraşmadan doğrudan kurmak için son sürüm kurulum dosyasını indirebilirsiniz (kurulum notu `.zip` dosyasının içerisindedir):

[![Kurulum Dosyasını İndir](https://img.shields.io/badge/İndir-Kernel%20Bank%20Setup-2ea44f?style=for-the-badge&logo=windows)](https://github.com/Sumeyraadiyaman/BankaOtomasyonu/releases/latest)

### Gereksinimler

- Visual Studio 2026 (.NET masaüstü geliştirme iş yükü)
- .NET 10 SDK
- SQL Server LocalDB (Visual Studio Installer'dan eklenebilir)
- DevExpress WinForms 26.1
- [Ollama](https://ollama.com) (yalnızca yapay zeka özelliği için)

### Adımlar

**1. Repoyu indirin**

```
git clone https://github.com/Sumeyraadiyaman/BankaOtomasyonu.git
cd BankaOtomasyonu
```

**2. Veritabanı bağlantısını tanımlayın**

Bağlantı dizesi güvenlik nedeniyle repoda bulunmaz, `BANKA_DB` ortam değişkeninden okunur:

```
setx BANKA_DB "Server=(localdb)\MSSQLLocalDB;Database=BankaOtomasyonuDb;Trusted_Connection=True;TrustServerCertificate=True"
```

> Bu komuttan sonra komut istemini ve Visual Studio'yu kapatıp yeniden açın.

**3. Veritabanını oluşturun**

```
dotnet tool install --global dotnet-ef --version 10.0.*
dotnet ef database update --project BankaOtomasyonu.DAL
```

**4. Örnek verileri ekleyin ve yönetici şifresini belirleyin**

```
dotnet run --project BankaOtomasyonu.KonsolTest
dotnet run --project BankaOtomasyonu.KonsolTest -- demo-veri
dotnet run --project BankaOtomasyonu.KonsolTest -- sifre-belirle test <şifreniz>
```

İlk komut örnek şube ve `test` kullanıcı adlı bir yönetici oluşturur. İkinci komut 5 müşteri, 8 hesap ve son 3 aya yayılmış işlemler ekler. Üçüncü komut yöneticinin şifresini belirler. Şifre koda yazılmaz.

**5. Yapay zeka modelini indirin (isteğe bağlı)**

```
ollama pull gemma4:e4b
```

> Yapay zeka analizi sırasında Ollama uygulamasının açık olması gerekir. İlk analiz, model belleğe yüklendiği için daha yavaş olabilir.

**6. Uygulamayı çalıştırın**

Visual Studio'da `BankaOtomasyonu.slnx` dosyasını açın, başlangıç projesi olarak **BankaOtomasyonu.UI**'ı seçin ve **F5** ile çalıştırın. `test` kullanıcı adı ve belirlediğiniz şifreyle giriş yapın.

## 📸 Ekran Görüntüleri

### Personel girişi

Şifre hash'lenerek saklanır, şifreyi göster/gizle düğmesi ve 3 hatalı denemede kilitlenme vardır.

![Personel girişi](docs/ekran-goruntuleri/01-giris.png)

### Ana sayfa

Özet kartları, son 6 ayın işlem hacmi grafiği ve son işlemler.

![Ana sayfa](docs/ekran-goruntuleri/02-ana-sayfa.png)

### Müşteri yönetimi

Arama kutulu liste, sağda seçili müşterinin bilgileri.

![Müşteri yönetimi](docs/ekran-goruntuleri/03-musteriler.png)

### Girdi doğrulama

Hatalı girişlerde kullanıcıya anlaşılır uyarı mesajı gösterilir.

![Girdi doğrulama](docs/ekran-goruntuleri/04-dogrulama.png)

### Hesap yönetimi

Vadeli ve vadesiz hesaplar; seçili hesabın IBAN, bakiye, faiz ve vade bilgileri.

![Hesap yönetimi](docs/ekran-goruntuleri/05-hesaplar.png)

### Havale

Alıcı hesap, müşteri adına göre aranabilir listeden seçilir.

![Havale](docs/ekran-goruntuleri/06-havale.png)

### EFT

Başka bankaya gönderim; IBAN mod-97 ile doğrulanır, masraf işlemden önce onaylatılır.

![EFT](docs/ekran-goruntuleri/07-eft.png)

### Yapay zeka ile müşteri analizi

Uygun ürünlere kural motoru karar verir, yerel dil modeli (Ollama) müşteriye özel bir değerlendirme yazar.

![Yapay zeka ile müşteri analizi](docs/ekran-goruntuleri/08-yapay-zeka.png)

### Şube yönetimi

Yalnızca Yönetici rolü erişebilir.

![Şube yönetimi](docs/ekran-goruntuleri/09-subeler.png)

### Personel yönetimi

Rol ve şube ataması, şifre değiştirme.

![Personel yönetimi](docs/ekran-goruntuleri/10-personeller.png)

### PDF dışa aktarma

İşlem dökümü başlık ve sayfa numarasıyla PDF olarak kaydedilir.

![PDF dışa aktarma](docs/ekran-goruntuleri/11-pdf.png)

### Rol tabanlı yetkilendirme

Gişe görevlisi ile girişte Yönetim menüsü görünmez.

![Rol tabanlı yetkilendirme](docs/ekran-goruntuleri/12-gise-gorevlisi.png)

## 🔒 Güvenlik Notları

- Veritabanı bağlantı dizesi repoda yoktur, ortam değişkeninden okunur.
- Şifreler düz metin olarak saklanmaz; her şifre rastgele bir tuzla PBKDF2 (SHA-256, 100.000 tekrar) kullanılarak hash'lenir.
- Hatalı girişte kullanıcı adının mı şifrenin mi yanlış olduğu söylenmez.
- Yapay zeka modeli yerel çalıştığı için müşteri verileri bilgisayardan dışarı çıkmaz. TC kimlik numarası modele gönderilmez.

## 🤖 Yapay Zeka Kullanımı Beyanı

Geliştirme sürecinde kod yazımı, açıklamalar ve hata ayıklama için yapay zeka asistanından (Claude) yardım alınmıştır.

## 👩‍💻 Geliştirici

**Sümeyra Adıyaman**
Fırat Üniversitesi · Yazılım Mühendisliği · Nesne Tabanlı Programlama Dönem Projesi
