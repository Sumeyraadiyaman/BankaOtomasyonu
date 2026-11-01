\# Veritabanı Tasarımı



Veritabanı: \*\*SQL Server LocalDB\*\* (Entity Framework Core, Code First)



\## ER Şeması



```mermaid

erDiagram

&#x20;   SUBELER ||--o{ HESAPLAR : "hesap acilir"

&#x20;   SUBELER ||--o{ PERSONELLER : "calisir"

&#x20;   MUSTERILER ||--o{ HESAPLAR : "sahiptir"

&#x20;   HESAPLAR ||--o{ ISLEMLER : "gonderen hesap"

&#x20;   HESAPLAR |o--o{ ISLEMLER : "alici hesap (havale)"

&#x20;   PERSONELLER ||--o{ ISLEMLER : "islemi yapar"



&#x20;   SUBELER {

&#x20;       int Id PK

&#x20;       nvarchar SubeKodu UK "4"

&#x20;       nvarchar SubeAdi "100"

&#x20;       nvarchar Sehir "50"

&#x20;       nvarchar Adres "250, bos olabilir"

&#x20;       nvarchar Telefon "15, bos olabilir"

&#x20;   }



&#x20;   MUSTERILER {

&#x20;       int Id PK

&#x20;       nvarchar TcKimlikNo UK "11"

&#x20;       nvarchar Ad "50"

&#x20;       nvarchar Soyad "50"

&#x20;       date DogumTarihi

&#x20;       nvarchar Telefon "15"

&#x20;       nvarchar Eposta "100, bos olabilir"

&#x20;       nvarchar Adres "250, bos olabilir"

&#x20;       datetime KayitTarihi

&#x20;       bit AktifMi

&#x20;   }



&#x20;   HESAPLAR {

&#x20;       int Id PK

&#x20;       nvarchar Iban UK "26"

&#x20;       nvarchar HesapTuru "Vadesiz / Vadeli"

&#x20;       decimal Bakiye "18,2"

&#x20;       nvarchar ParaBirimi "TRY / USD / EUR"

&#x20;       datetime AcilisTarihi

&#x20;       bit AktifMi

&#x20;       decimal FaizOrani "5,2 - sadece vadeli"

&#x20;       date VadeBitisTarihi "sadece vadeli"

&#x20;       int MusteriId FK

&#x20;       int SubeId FK

&#x20;   }



&#x20;   ISLEMLER {

&#x20;       int Id PK

&#x20;       nvarchar IslemTuru "ParaYatirma / ParaCekme / Havale"

&#x20;       decimal Tutar "18,2 - her zaman pozitif"

&#x20;       datetime IslemTarihi

&#x20;       nvarchar Aciklama "250, bos olabilir"

&#x20;       int HesapId FK

&#x20;       int KarsiHesapId FK "sadece havalede"

&#x20;       int PersonelId FK

&#x20;   }



&#x20;   PERSONELLER {

&#x20;       int Id PK

&#x20;       nvarchar KullaniciAdi UK "50"

&#x20;       nvarchar SifreHash "255"

&#x20;       nvarchar Ad "50"

&#x20;       nvarchar Soyad "50"

&#x20;       nvarchar Rol "Yonetici / GiseGorevlisi"

&#x20;       bit AktifMi

&#x20;       int SubeId FK

&#x20;   }

```



\## Tasarım Kararları



\- \*\*Para tutarları\*\* `decimal(18,2)` ile saklanır; bu yüzden SQLite yerine SQL Server seçildi.

\- \*\*Vadesiz ve vadeli hesaplar tek tabloda\*\* tutulur, `HesapTuru` sütunuyla ayrılır (C# tarafında kalıtım: `Hesap` → `VadesizHesap`, `VadeliHesap`).

\- \*\*Bakiye saklanır\*\* ve her işlemle birlikte güncellenir (performans için bilinçli istisna).

\- \*\*Havale tek satırdır:\*\* `HesapId` gönderen, `KarsiHesapId` alıcı hesaptır. Havale yalnızca aynı para birimindeki hesaplar arasında yapılabilir.

\- \*\*İşlemler silinmez ve değiştirilmez;\*\* hatalı işlem ters işlemle düzeltilir.

\- \*\*Müşteri, hesap ve personel silinmek yerine pasife alınır\*\* (`AktifMi`), böylece işlem geçmişi korunur.

\- \*\*Şifreler düz metin olarak değil, hash olarak saklanır.\*\*

