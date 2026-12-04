# 🏦 Banka Otomasyonu

Banka personelinin (gişe görevlisi ve yönetici) kullandığı, **müşteri, hesap ve para işlemlerini** yöneten bir masaüstü uygulaması.
Fırat Üniversitesi Yazılım Mühendisliği **Nesne Tabanlı Programlama** dersi dönem projesi olarak geliştirilmiştir.

---

## ✨ Özellikler

- **Personel girişi:** Kullanıcı adı ve şifre ile giriş, 3 hatalı denemede kilitlenme. Şifreler PBKDF2 + tuz ile hash'lenerek saklanır.
- **Rol tabanlı yetkilendirme:** Şube ve personel ekranlarını yalnızca **Yönetici** rolü açabilir.
- **Müşteri yönetimi:** Ekleme, listeleme, güncelleme, silme. TC kimlik no, yaş (18+) ve zorunlu alan kontrolleri.
- **Hesap yönetimi:** Vadesiz ve vadeli hesap açma, otomatik IBAN üretimi, TRY / USD / EUR para birimleri, hesap kapatma.
- **Para işlemleri:** Para yatırma, para çekme ve IBAN ile havale. Yetersiz bakiye, vade ve para birimi kuralları.
- **İşlem geçmişi:** Tüm hareketlerin tarih, tutar, hesap, karşı hesap ve işlemi yapan personel bilgisiyle listesi.
- **Şube ve personel yönetimi**
- **🤖 Yapay zeka ile müşteri analizi:** Müşterinin hesap ve işlem verileri yerel bir dil modeline gönderilir. Model; genel durum, dikkat çeken noktalar ve ürün önerisi içeren bir değerlendirme yazar.
- **Yumuşak silme:** İşlem geçmişi olan müşteri, hesap ve personel silinmez, pasife alınır. Böylece geçmiş kayıtlar asla kaybolmaz.

## 🛠️ Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil ve platform | C# · .NET 10 · Windows Forms |
| Geliştirme ortamı | Visual Studio 2026 |
| Arayüz | DevExpress WinForms 26.1 (Ribbon, GridControl, LookUpEdit, LayoutControl) |
| Veritabanı | SQL Server LocalDB |
| Veri erişimi | Entity Framework Core 10 (Code First, Migrations) |
| Yapay zeka | Ollama + `gemma4:e4b` modeli (yerel çalışır) |
| Sürüm kontrolü | Git · GitHub |

## 🧱 Mimari

Uygulama **katmanlı mimari** ile geliştirilmiştir. Her katman yalnızca altındaki katmanı tanır.

```
BankaOtomasyonu.UI         →  DevExpress ekranları (Giriş, Ana Form, Müşteri, Hesap, İşlem, Şube, Personel, Analiz)
BankaOtomasyonu.BLL        →  İş kuralları ve servisler (IslemServisi, MusteriServisi, OllamaServisi ...)
BankaOtomasyonu.DAL        →  Veri erişimi (BankaContext, IRepository<T>, Repository<T>, Migrations)
BankaOtomasyonu.Entities   →  Varlık sınıfları (Musteri, Hesap, VadeliHesap, Islem, Personel, Sube ...)
BankaOtomasyonu.KonsolTest →  İş mantığı testleri, örnek veri ve yönetici komutları
```

## 🗄️ Veritabanı

5 tablo ve aralarındaki ilişkiler: **Subeler, Musteriler, Hesaplar, Islemler, Personeller**.
Vadesiz ve vadeli hesaplar tek tabloda tutulur ve `HesapTuru` sütunuyla ayrılır.

ER şeması ve tasarım kararları: [docs/veritabani-tasarimi.md](docs/veritabani-tasarimi.md)

## 🎓 Kullanılan OOP Kavramları

| Kavram | Nerede |
|---|---|
| Kapsülleme | `Musteri.TcKimlikNo`, `Sube.SubeKodu`, `Islem.Tutar` doğrulamalı özellikler; `Hesap.Bakiye` yalnızca `ParaYatir` / `ParaCek` ile değişir |
| Soyut sınıf | `Hesap` (abstract) |
| Kalıtım | `VadesizHesap : Hesap`, `VadeliHesap : Hesap`, `BankaContext : DbContext`, formlar `: XtraForm` |
| Çok biçimlilik | `VadeliHesap.ParaCek` metodu `override` edilir (vade dolmadan para çekilemez) |
| Interface | `IRepository<T>`, `IYapayZekaServisi` |
| Generic | `IRepository<T>`, `Repository<T>` |
| Koleksiyonlar | `List<T>`, LINQ sorguları |
| Enum | `Rol`, `ParaBirimi`, `IslemTuru` |
| İstisna yönetimi | Servislerde ve ekranlarda `try / catch`, kullanıcıya anlaşılır hata mesajları |

## 🚀 Kurulum ve Çalıştırma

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
dotnet ef database update --project BankaOtomasyonu.DAL --startup-project BankaOtomasyonu.DAL
```

**4. Örnek verileri ekleyin ve yönetici şifresini belirleyin**

```
dotnet run --project BankaOtomasyonu.KonsolTest
dotnet run --project BankaOtomasyonu.KonsolTest -- sifre-belirle test <şifreniz>
```

İlk komut örnek şube, müşteri, hesap ve `test` kullanıcı adlı bir yönetici oluşturur. İkinci komut bu yöneticinin şifresini belirler. Şifre koda yazılmaz.

**5. Yapay zeka modelini indirin (isteğe bağlı)**

```
ollama pull gemma4:e4b
```

> Yapay zeka analizi sırasında Ollama uygulamasının açık olması gerekir.

**6. Uygulamayı çalıştırın**

Visual Studio'da `BankaOtomasyonu.slnx` dosyasını açın, başlangıç projesi olarak **BankaOtomasyonu.UI**'ı seçin ve **F5** ile çalıştırın. `test` kullanıcı adı ve belirlediğiniz şifreyle giriş yapın.

## 📸 Ekran Görüntüleri

*(Eklenecek)*

## 🔒 Güvenlik Notları

- Veritabanı bağlantı dizesi repoda yoktur, ortam değişkeninden okunur.
- Şifreler düz metin olarak saklanmaz; her şifre rastgele bir tuzla PBKDF2 (SHA-256, 100.000 tekrar) kullanılarak hash'lenir.
- Yapay zeka modeli yerel çalıştığı için müşteri verileri bilgisayardan dışarı çıkmaz. TC kimlik numarası modele gönderilmez.

## 🤖 Yapay Zeka Kullanımı Beyanı

Geliştirme sürecinde kod yazımı, açıklamalar ve hata ayıklama için yapay zeka asistanından (Claude) yardım alınmıştır.

## 👩‍💻 Geliştirici

**Sümeyra Adıyaman**
Fırat Üniversitesi · Yazılım Mühendisliği · Nesne Tabanlı Programlama Dönem Projesi
