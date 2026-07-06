# 🥬 Organi | Organik Gıda E-Ticaret Platformu

**Organi**, ASP.NET Core MVC ile geliştirilmiş, organik gıda satışı yapan tam kapsamlı bir e-ticaret platformudur. Proje; müşteri tarafı (mağaza) ve yönetici tarafı (admin panel) olmak üzere iki ayrı arayüzden oluşur ve katmanlı mimari ile birlikte çeşitli tasarım desenleri (design patterns) kullanılarak inşa edilmiştir.

---

## 📋 İçindekiler

- [Proje Hakkında](#-proje-hakkında)
- [Özellikler](#-özellikler)
- [Kullanılan Tasarım Desenleri](#️-kullanılan-tasarım-desenleri)
- [Kullanılan Teknolojiler](#-kullanılan-teknolojiler)
- [Ekran Görüntüleri](#-ekran-görüntüleri)
- [Kurulum](#-kurulum)
- [Proje Yapısı](#-proje-yapısı)
- [İletişim](#-i̇letişim)

---

## 📖 Proje Hakkında

Organi, kullanıcıların organik/doğal ürünleri kolayca keşfedip satın alabildiği; yöneticilerin ise ürün, kategori, yorum, kampanya ve içerik yönetimini tek bir panelden yapabildiği bir platformdur. Proje kapsamında yazılım mimarisi prensiplerine (SOLID, ayrık sorumluluk, test edilebilirlik) uygun şekilde **5 farklı tasarım deseni** canlı senaryolarda uygulanmıştır.

## ✨ Özellikler

### 🛍️ Müşteri Tarafı
- Responsive ana sayfa (hero alanları, öne çıkan ürünler, blog, referanslar)
- Kategoriye, fiyata ve arama terimine göre filtrelenebilen ürün listeleme
- Ürün karşılaştırma sayfası (besin değerleri, fiyat, puan bazlı kıyaslama)
- Sepet yönetimi (adet artırma/azaltma, toplam tutar hesaplama)
- Sipariş oluşturma ve sipariş onay ekranı
- ASP.NET Core Identity ile kayıt / giriş / üyelik yönetimi
- Favoriler (istek listesi)
- Bülten aboneliği ve otomatik e-posta bildirimleri (hoş geldin, indirim kodu, taze ürün duyurusu)

### 🛠️ Admin Paneli
- Ürün yönetimi (ekleme, düzenleme, silme, stok/puan/durum takibi)
- Kategori ve etiket yönetimi
- Ana sayfa içerik yönetimi (hizmet kartları, hakkımızda, trendler, bloklar)
- Müşteri yorumları yönetimi
- Müşteri listesi ve bülten abonesi takibi
- Mesaj/bildirim merkezi

## 🏗️ Kullanılan Tasarım Desenleri

| # | Desen | Kullanım Alanı | Amaç |
|---|-------|-----------------|------|
| 1 | **Repository Pattern** | Ürün CRUD işlemleri | Veri erişim katmanını iş mantığından soyutlayarak test edilebilirliği ve bakımı kolaylaştırmak |
| 2 | **CQRS (Command Query Responsibility Segregation)** | Ürün listeleme | Okuma (query) ve yazma (command) işlemlerini birbirinden ayırarak listeleme performansını ve sorgu esnekliğini artırmak |
| 3 | **Observer Pattern** | Kayıt sonrası e-posta bildirimi | Kullanıcı kaydı gerçekleştiğinde ilgili servislerin (mail gönderimi vb.) otomatik ve gevşek bağlı (loosely coupled) şekilde tetiklenmesini sağlamak |
| 4 | **Chain of Responsibility** | Sepet doğrulama | Sepete ürün eklerken stok kontrolü, fiyat doğrulama, kullanıcı doğrulama gibi adımların sırayla ve bağımsız şekilde işlenmesini sağlamak |
| 5 | **Unit of Work** | Sipariş oluşturma | Sipariş oluşturma sürecindeki birden fazla veritabanı işlemini (stok düşme, sipariş kaydı, sepeti temizleme) tek bir transaction içinde tutarlı şekilde yönetmek |

## 🛠️ Kullanılan Teknolojiler

- **Backend:** ASP.NET Core MVC (.NET)
- **Kimlik Doğrulama:** ASP.NET Core Identity
- **Veri Erişimi:** Entity Framework Core
- **Veritabanı:** MSSQL Server
- **Frontend:** HTML5, CSS3, Bootstrap, JavaScript
- **Mimari:** Katmanlı Mimari (Layered Architecture) + Repository, CQRS, Observer, Chain of Responsibility, Unit of Work desenleri

## 📸 Ekran Görüntüleri

### 🏠 Ana Sayfa

**Karşılama ve tanıtım alanı** — çiftlik görselleri, marka mesajı ve "Abone Ol" çağrısı içeren hero bölümü.
![Ana Sayfa Hero](Ogranic/wwwroot/images/3.png)

**Alternatif hero düzeni** — organik sebze/gıda görselleriyle desteklenen tanıtım alanı ve öne çıkan hizmet ikonları (ücretsiz teslimat, kampanyalar, indirim).
![Ana Sayfa Hero 2](Ogranic/wwwroot/images/2.png)

### 🛒 Ürünler

**Öne çıkan ürünler grid görünümü** — puan, indirimli/normal fiyat bilgisiyle listelenen organik ürün kartları.
![Ürün Grid](Ogranic/wwwroot/images/4.png)

**Ürün detay sayfası** — içindekiler, önerilen kullanım, uyarı ve etki bilgilerinin dairesel bir tasarımla sunulduğu detay ekranı.
![Ürün Detay](Ogranic/wwwroot/images/5.png)

**Kampanya banner'ı ve kaliteli ürünler bölümü** — indirim oranlı ürün kartları ile "Tümünü Gör" bağlantısı.
![Ürünler Banner](Ogranic/wwwroot/images/6.png)

**Ürün listeleme ve filtreleme sayfası** — kategori filtreleri, fiyat aralığı filtresi, trend ürünler ve sayfalama (pagination) içeren tam liste görünümü.
![Ürün Listeleme ve Filtreleme](Ogranic/wwwroot/images/9.png)

**Ürün karşılaştırma sayfası** — seçilen ürünlerin fiyat, puan, kalori, protein, yağ, karbonhidrat ve menşei bilgilerine göre yan yana kıyaslanması.
![Ürün Karşılaştırma](Ogranic/wwwroot/images/1.png)

### 📰 Blog & Sosyal Kanıt

**Blog yazıları listesi** — organik tarım, sağlıklı beslenme ve saklama yöntemleri konulu içerikler.
![Blog Sayfası](Ogranic/wwwroot/images/7.png)

**Müşteri yorumları ve Instagram akışı** — müşteri testimonial'ı ve sosyal medya galerisi.
![Müşteri Yorumları & Instagram](Ogranic/wwwroot/images/8.png)

### 👤 Üyelik (ASP.NET Core Identity)

**Giriş yap ekranı** — kullanıcı adı/şifre ile giriş formu ve marka avantajlarının vurgulandığı yan panel.
![Giriş Yap](Ogranic/wwwroot/images/10.png)

**Kayıt ol ekranı** — ad, soyad, e-posta, kullanıcı adı ve şifre bilgileriyle yeni hesap oluşturma formu.
![Kayıt Ol](Ogranic/wwwroot/images/12.png)

### 🛍️ Sepet & Sipariş

**Sepetim sayfası** — sepetteki ürünler, adet güncelleme, ara toplam ve "Siparişi Tamamla" işlemi.
![Sepetim](Ogranic/wwwroot/images/13.png)

**Sipariş onay ekranı** — sipariş numarası ile birlikte başarılı sipariş bildirimi.
![Sipariş Alındı](Ogranic/wwwroot/images/14.png)

### 🛠️ Admin Paneli

**Ürün yönetimi listesi** — toplam/aktif/stokta olmayan/indirimli ürün sayaçları, sıralama seçenekleri ve ürün bazlı düzenleme/silme işlemleri.
![Admin - Ürün Listesi](Ogranic/wwwroot/images/15.png)

**Müşteri yorumları yönetimi** — sitede yayınlanan yorumların listelenmesi, düzenlenmesi ve durum (aktif/pasif) yönetimi.
![Admin - Müşteri Yorumları](Ogranic/wwwroot/images/16.png)

**Hizmetler (ana sayfa özellik kartları) yönetimi** — "Ücretsiz Teslimat", "Haftanın Kampanyaları" gibi ana sayfa kartlarının içerik yönetimi.
![Admin - Hizmetler](Ogranic/wwwroot/images/17.png)

### 📧 Otomatik E-posta Bildirimleri (Observer Pattern)

**Aylık taze ürün duyuru maili** — o ay öne çıkan ürünlerin kullanıcıya otomatik bildirimi.
![Mail - Taze Ürünler](Ogranic/wwwroot/images/18.png)

**Özel indirim kodu maili** — kullanıcıya özel oluşturulan indirim kodunun otomatik gönderimi.
![Mail - İndirim Kodu](Ogranic/wwwroot/images/19.png)

**Hoş geldin maili** — yeni üyelik sonrası otomatik tetiklenen karşılama e-postası.
![Mail - Hoş Geldin](Ogranic/wwwroot/images/20.png)

## 🚀 Kurulum

Projeyi yerel makinenizde çalıştırmak için:

```bash
# 1. Depoyu klonlayın
git clone https://github.com/isiktasyahya/Organi.git
cd Organi

# 2. Bağımlılıkları yükleyin
dotnet restore

# 3. appsettings.json içindeki bağlantı dizesini kendi SQL Server bilgilerinize göre düzenleyin
#   "ConnectionStrings": {
#     "DefaultConnection": "Server=.;Database=OrganiDb;Trusted_Connection=True;TrustServerCertificate=True"
#   }

# 4. Veritabanı migration'larını uygulayın
dotnet ef database update

# 5. Projeyi çalıştırın
dotnet run
```

Proje ayağa kalktıktan sonra tarayıcınızdan `https://localhost:<port>` adresine giderek mağazayı, admin panel rotası üzerinden yönetim panelini görüntüleyebilirsiniz.

## 📂 Proje Yapısı

```
Organi (repo)/
└── Ogranic/                          # Proje klasörü
    ├── ChainOfResponsibilityPattern/   # Sepet doğrulama zinciri
    ├── Context/
    ├── Controllers/
    ├── CQRSPattern/                     # Ürün listeleme (Command/Query)
    ├── DataAccess/                       # Repository Pattern
    ├── Entities/
    ├── Migrations/
    ├── Models/
    ├── ObserverPattern/                  # Kayıt sonrası mail bildirimi
    ├── UnitOfWorkPattern/                 # Sipariş oluşturma
    ├── ViewComponents/
    ├── Views/
    ├── wwwroot/
    │   └── images/                        # README görselleri burada
    ├── appsettings.json
    └── Program.cs
├── .gitignore
└── README.md
```

## 👤 İletişim

Sorularınız veya geri bildirimleriniz için benimle iletişime geçebilirsiniz.

- **GitHub:** [github.com/isiktasyahya](https://github.com/isiktasyahya)
- **LinkedIn:** [linkedin.com/in/isiktasyahya](https://linkedin.com/in/isiktasyahya)

---

⭐ Projeyi beğendiyseniz yıldız vermeyi unutmayın!
