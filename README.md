# TurkceAraclar

Türkçeye özgü işler için küçük bir C# kütüphanesi: TC kimlik no ve IBAN doğrulama,
kültüre uygun Türkçe büyük/küçük harf, slug üretme, sayıyı ve parayı yazıya çevirme.

*A C# library for Turkey-specific tasks: Turkish ID and IBAN validation, Turkish casing, slugs and number-to-words.*

## Modüller

| Namespace | İçerik | Durum |
|---|---|---|
| `TurkceAraclar.Dogrulama` | TC kimlik no, IBAN doğrulama | Hazır |
| `TurkceAraclar.Metin` | Türkçe büyük/küçük harf, slug | Hazır |
| `TurkceAraclar.Tipler` | `TcKimlikNo`, `Iban` değer nesneleri | Hazır |
| `TurkceAraclar.Sayilar` | Sayıyı ve parayı yazıya çevirme | Hazır |

## Kurulum

Paket henüz NuGet.org'da yayınlanmadı. Yerel bir NuGet paketi olarak kullanmak için:

```
git clone https://github.com/IlaydaG/TurkceAraclar.git
cd TurkceAraclar
dotnet pack src/TurkceAraclar -c Release -o ./paketler
dotnet add <senin-projen> package TurkceAraclar --source ./paketler
```

Ya da proje referansı olarak: `dotnet add <senin-projen> reference TurkceAraclar/src/TurkceAraclar`

Tüm public metotların XML dokümantasyonu vardır; Visual Studio ve VS Code'da metodun üzerine
gelince açıklaması ve örneği görünür.

## Kullanım

```csharp
using TurkceAraclar.Dogrulama;
using TurkceAraclar.Metin;
using TurkceAraclar.Sayilar;
using TurkceAraclar.Tipler;

TcKimlikNoDogrulayici.GecerliMi("10000000146");             // true
IbanDogrulayici.GecerliMi("TR33 0006 1005 1978 6457 8413 26"); // true (boşluklu ve küçük harf de olur)

"istanbul".TurkceBuyukHarf();         // "İSTANBUL"
"istanbul".ToUpperInvariant();        // "ISTANBUL"  <- Türkçe için yanlış
"IŞIK".TurkceKucukHarf();             // "ışık"
"ankara ve izmir".BasHarfleriBuyut(); // "Ankara Ve İzmir"

"Çok Güzel Ürün!".SlugYap();          // "cok-guzel-urun"
"Çok Güzel Ürün".SlugYap(9);          // "cok-guzel"  (en fazla 9 karakter)
"Kâğıt Hâlâ".SlugYap();               // "kagit-hala"

if (TcKimlikNo.TryParse("10000000146", out var tc))
    Console.WriteLine(tc);            // 10000000146

var iban = Iban.Parse("tr330006100519786457841326"); // geçersizse FormatException
iban.Deger;                           // "TR330006100519786457841326"
iban.ToString();                      // "TR33 0006 1005 1978 6457 8413 26"
iban.BankaKodu;                       // "00061"

SayiYazi.Cevir(1250);                 // "bin iki yüz elli"
SayiYazi.Cevir(1_000_001);            // "bir milyon bir"
SayiYazi.ParaCevir(12.50m);           // "on iki lira elli kuruş"
SayiYazi.ParaCevir(99.995m);          // "yüz lira" (kuruş 2 haneye yuvarlanır)
```

`TcKimlikNo` ve `Iban` geçersiz bir değerle oluşturulamaz. Bir metot `string` yerine `TcKimlikNo`
parametresi alırsa, içindeki numaranın geçerli olduğu garantidir; tekrar kontrol etmeye gerek yoktur.

Neden gerekli? Türkçede `i` ile `ı`, `İ` ile `I` farklı harflerdir. Düz `ToUpper()` bilgisayarın
dil ayarına bağlıdır ve yanlış harf üretebilir.

## Tasarım kararları

- **IBAN mod 97:** `BigInteger` yerine parça parça mod alma seçildi. 28 haneli sayıyı hiç oluşturmadan,
  her rakamda `kalan = (kalan * 10 + rakam) % 97` ile küçük bir `int` üzerinde çalışır; ek bellek ve
  ek bağımlılık gerektirmez.
- **`default(TcKimlikNo)` sorunu:** `struct` olduğu için `default` yazılınca constructor çalışmadan,
  değeri `null` olan bir nesne oluşur. Seçenekler: (a) `record class`'a geçmek, (b) `struct`'ta kalıp
  `Deger` okunurken `null` ise exception fırlatmak, (c) riski kabul edip belgelemek. **(b) seçildi:**
  `struct` kopyalanması ucuz ve `null` olamayan bir tip olarak kalıyor; `default` nesne sessizce yanlış
  bir değer taşımak yerine ilk kullanımda `InvalidOperationException` ile hemen fark ediliyor.
  (a) da sorunu tam çözmezdi, çünkü bir `class` değişkeni de `null` olabilir.

## Proje yapısı

- `src/TurkceAraclar`: kütüphane (classlib)
- `tests/TurkceAraclar.Tests`: xUnit testleri
- `samples/TurkceAraclar.Ornek`: kütüphaneyi **NuGet paketi olarak** kullanan console uygulaması

## Derleme ve test

Örnek uygulama kütüphaneyi `paketler/` klasöründeki yerel paketten alır. Bu klasör git'te yoktur,
bu yüzden yeni klonladıysan önce paketi oluştur:

```
dotnet pack src/TurkceAraclar -c Release -o ./paketler
dotnet build
dotnet test
dotnet run --project samples/TurkceAraclar.Ornek
```

Testler kütüphaneyi proje referansıyla kullanır; sadece test için paket gerekmez:
`dotnet test tests/TurkceAraclar.Tests`

## Versiyonlar

| Versiyon | Değişiklik | Tür |
|---|---|---|
| 1.0.0 | İlk sürüm | |
| 1.0.1 | Slug: şapkalı harfler (â, î, û) artık doğru eşleniyor | PATCH: hata düzeltme |
| 1.1.0 | `Iban.BankaKodu` eklendi | MINOR: yeni özellik |

Gereken: .NET SDK 9 veya üstü.

Kök klasördeki `Directory.Build.props` tüm projelere ortak ayarları uygular: nullable reference
types açık ve uyarılar hata sayılır (`TreatWarningsAsErrors`). Yani derleme sıfır uyarıyla bitmek zorundadır.
