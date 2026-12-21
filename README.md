# TurkceAraclar

Türkçeye özgü işler için küçük bir C# kütüphanesi: TC kimlik no ve IBAN doğrulama,
kültüre uygun Türkçe büyük/küçük harf, slug üretme, sayıyı ve parayı yazıya çevirme.

*A C# library for Turkey-specific tasks: Turkish ID and IBAN validation, Turkish casing, slugs and number-to-words.*

## Modüller

| Namespace | İçerik | Durum |
|---|---|---|
| `TurkceAraclar.Dogrulama` | TC kimlik no, IBAN doğrulama | Hazır |
| `TurkceAraclar.Metin` | Türkçe büyük/küçük harf, slug | Hazır |
| `TurkceAraclar.Tipler` | `TcKimlikNo`, `Iban` değer nesneleri | Planlandı |
| `TurkceAraclar.Sayilar` | Sayıyı ve parayı yazıya çevirme | Planlandı |

## Kullanım

```csharp
using TurkceAraclar.Dogrulama;
using TurkceAraclar.Metin;

TcKimlikNoDogrulayici.GecerliMi("10000000146");             // true
IbanDogrulayici.GecerliMi("TR33 0006 1005 1978 6457 8413 26"); // true (boşluklu ve küçük harf de olur)

"istanbul".TurkceBuyukHarf();         // "İSTANBUL"
"istanbul".ToUpperInvariant();        // "ISTANBUL"  <- Türkçe için yanlış
"IŞIK".TurkceKucukHarf();             // "ışık"
"ankara ve izmir".BasHarfleriBuyut(); // "Ankara Ve İzmir"

"Çok Güzel Ürün!".SlugYap();          // "cok-guzel-urun"
"Çok Güzel Ürün".SlugYap(9);          // "cok-guzel"  (en fazla 9 karakter)
```

Neden gerekli? Türkçede `i` ile `ı`, `İ` ile `I` farklı harflerdir. Düz `ToUpper()` bilgisayarın
dil ayarına bağlıdır ve yanlış harf üretebilir.

## Tasarım kararları

- **IBAN mod 97:** `BigInteger` yerine parça parça mod alma seçildi. 28 haneli sayıyı hiç oluşturmadan,
  her rakamda `kalan = (kalan * 10 + rakam) % 97` ile küçük bir `int` üzerinde çalışır; ek bellek ve
  ek bağımlılık gerektirmez.

## Proje yapısı

- `src/TurkceAraclar`: kütüphane (classlib)
- `tests/TurkceAraclar.Tests`: xUnit testleri
- `samples/TurkceAraclar.Ornek`: kütüphaneyi deneyen console uygulaması

## Derleme ve test

```
dotnet build
dotnet test
dotnet run --project samples/TurkceAraclar.Ornek
```

Gereken: .NET SDK 8 veya üstü.
