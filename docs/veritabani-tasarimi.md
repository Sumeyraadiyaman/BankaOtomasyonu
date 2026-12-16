# Veritabanı Tasarımı

Veritabanı: **SQL Server LocalDB** · Veri erişimi: **Entity Framework Core 10 (Code First)**

Tablolar üç migration ile oluşturuldu:

| Migration | Ne ekledi |
|---|---|
| `IlkOlusturma` | Subeler, Musteriler, Hesaplar, Islemler, Personeller |
| `UrunKatalogu` | Urunler tablosu (7 hazır ürünle) ve `Musteriler.AylikGelir` |
| `EftAlanlari` | `Islemler.AliciIban`, `AliciAdSoyad`, `Masraf` |

## ER Şeması

```mermaid
erDiagram
    SUBELER ||--o{ HESAPLAR : "hesap acilir"
    SUBELER ||--o{ PERSONELLER : "calisir"
    MUSTERILER ||--o{ HESAPLAR : "sahiptir"
    HESAPLAR ||--o{ ISLEMLER : "gonderen hesap"
    HESAPLAR |o--o{ ISLEMLER : "alici hesap (havale)"
    PERSONELLER ||--o{ ISLEMLER : "islemi yapar"

    SUBELER {
        int Id PK
        nvarchar SubeKodu UK "4"
        nvarchar SubeAdi "100"
        nvarchar Sehir "50"
        nvarchar Adres "250, bos olabilir"
        nvarchar Telefon "15, bos olabilir"
    }

    MUSTERILER {
        int Id PK
        nvarchar TcKimlikNo UK "11"
        nvarchar Ad "50"
        nvarchar Soyad "50"
        date DogumTarihi
        nvarchar Telefon "15"
        nvarchar Eposta "100, bos olabilir"
        nvarchar Adres "250, bos olabilir"
        decimal AylikGelir "18,2"
        datetime KayitTarihi
        bit AktifMi
    }

    HESAPLAR {
        int Id PK
        nvarchar Iban UK "26"
        nvarchar HesapTuru "Vadesiz / Vadeli"
        decimal Bakiye "18,2"
        nvarchar ParaBirimi "TRY / USD / EUR"
        datetime AcilisTarihi
        bit AktifMi
        decimal FaizOrani "5,2 - sadece vadeli"
        date VadeBitisTarihi "sadece vadeli"
        int MusteriId FK
        int SubeId FK
    }

    ISLEMLER {
        int Id PK
        nvarchar IslemTuru "ParaYatirma / ParaCekme / Havale / Eft"
        decimal Tutar "18,2 - her zaman pozitif"
        datetime IslemTarihi
        nvarchar Aciklama "250, bos olabilir"
        int HesapId FK
        int KarsiHesapId FK "sadece havalede"
        nvarchar AliciIban "26, sadece EFT"
        nvarchar AliciAdSoyad "100, sadece EFT"
        decimal Masraf "18,2"
        int PersonelId FK
    }

    PERSONELLER {
        int Id PK
        nvarchar KullaniciAdi UK "50"
        nvarchar SifreHash "255"
        nvarchar Ad "50"
        nvarchar Soyad "50"
        nvarchar Rol "Yonetici / GiseGorevlisi"
        bit AktifMi
        int SubeId FK
    }

    URUNLER {
        int Id PK
        nvarchar Ad "100"
        nvarchar Kategori "KrediKarti / Kredi / Mevduat / Doviz"
        nvarchar Aciklama "250"
        int MinimumYas
        decimal MinimumAylikGelir "18,2"
        decimal MinimumToplamBakiye "18,2"
        bit AktifMi
    }
```

> `URUNLER` tablosu hiçbir tabloya yabancı anahtarla bağlı değildir. Müşteriyle eşleşmesini `UrunOneriServisi` kodla yapar.

## Tasarım Kararları

- **Para tutarları `decimal(18,2)` ile saklanır.** Kayan noktalı sayılar (`float`) kuruşlarda yuvarlama hatası yapar.
- **Vadesiz ve vadeli hesaplar tek tabloda tutulur** ve `HesapTuru` sütunuyla ayrılır. C# tarafında bu bir kalıtımdır (`Hesap` → `VadesizHesap`, `VadeliHesap`); EF Core buna Table-per-Hierarchy der.
- **Bakiye saklanır** ve her işlemle birlikte güncellenir (performans için bilinçli tercih).
- **Havale tek satırdır:** `HesapId` gönderen, `KarsiHesapId` alıcı hesaptır. Havale yalnızca aynı para birimindeki hesaplar arasında yapılabilir.
- **EFT'de alıcı başka bankadadır**, veritabanımızda kaydı yoktur. Bu yüzden alıcının IBAN'ı ve adı ilişki yerine düz metin olarak saklanır. EFT yalnızca TL hesaplardan yapılır ve 5 TL masraf alınır.
- **Ürün uygunluğu kaydedilmez,** her analizde kurallarla yeniden hesaplanır. Müşterinin geliri değişince öneri de kendiliğinden güncellenir.
- **İşlemler silinmez ve değiştirilmez;** hatalı işlem ters işlemle düzeltilir.
- **Müşteri, hesap ve personel silinmek yerine pasife alınır** (`AktifMi`), böylece işlem geçmişi korunur.
- **Silme davranışı `Restrict`:** Bağlı kaydı olan bir şube veya müşteri silinemez, zincirleme silme yapılmaz.
- **TC kimlik no, IBAN, şube kodu ve kullanıcı adı benzersizdir** (unique index).
- **Şifreler düz metin olarak değil,** PBKDF2 (SHA-256, 100.000 tekrar) ve rastgele tuzla hash'lenerek saklanır.
