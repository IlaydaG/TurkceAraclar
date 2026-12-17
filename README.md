# TurkceAraclar

A small C# library for Turkey-specific tasks: Turkish ID number (TC Kimlik No) and IBAN validation,
culture-correct Turkish upper/lower case, URL slugs, and converting numbers and money amounts to Turkish words.

*"Türkçe Araçlar" means "Turkish Tools".* This project is being built step by step as a way to learn .NET and C#.

## Features

| Namespace | What it does | Status |
|---|---|---|
| `TurkceAraclar.Dogrulama` | Validation: Turkish ID number, IBAN | ID number done |
| `TurkceAraclar.Metin` | Text: Turkish upper/lower case, slugs | Case conversion done |
| `TurkceAraclar.Tipler` | Value types: `TcKimlikNo`, `Iban` | Planned |
| `TurkceAraclar.Sayilar` | Numbers and money to Turkish words | Planned |

## Usage

```csharp
using TurkceAraclar.Dogrulama;
using TurkceAraclar.Metin;

TcKimlikNoDogrulayici.GecerliMi("10000000146");   // true

"istanbul".TurkceBuyukHarf();       // "İSTANBUL"
"istanbul".ToUpperInvariant();      // "ISTANBUL"  <- wrong for Turkish (dotless I)
"IŞIK".TurkceKucukHarf();           // "ışık"
"ankara ve izmir".BasHarfleriBuyut(); // "Ankara Ve İzmir"
```

Why this matters: in Turkish, `i` and `ı` are different letters, and so are `İ` and `I`.
A plain `ToUpper()` depends on the machine's culture settings and can produce the wrong letter.

## Project structure

- `src/TurkceAraclar`: the library (classlib)
- `tests/TurkceAraclar.Tests`: xUnit tests
- `samples/TurkceAraclar.Ornek`: a console app that tries out the library

## Build and test

```
dotnet build
dotnet test
dotnet run --project samples/TurkceAraclar.Ornek
```

Requires the .NET SDK 8 or later.
