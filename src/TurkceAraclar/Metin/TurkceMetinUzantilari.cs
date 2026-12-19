using System.Globalization;
using System.Text;

namespace TurkceAraclar.Metin;

public static class TurkceMetinUzantilari
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    private static readonly Dictionary<char, char> Esleme = new()
    {
        ['ç'] = 'c',
        ['ğ'] = 'g',
        ['ı'] = 'i',
        ['ö'] = 'o',
        ['ş'] = 's',
        ['ü'] = 'u',
    };

    public static string TurkceBuyukHarf(this string metin)
    {
        ArgumentNullException.ThrowIfNull(metin);
        return metin.ToUpper(Turkce);
    }

    public static string TurkceKucukHarf(this string metin)
    {
        ArgumentNullException.ThrowIfNull(metin);
        return metin.ToLower(Turkce);
    }

    public static string BasHarfleriBuyut(this string metin)
    {
        ArgumentNullException.ThrowIfNull(metin);

        var sonuc = new StringBuilder(metin.Length);
        bool kelimeBasi = true;

        foreach (char karakter in metin)
        {
            if (char.IsWhiteSpace(karakter))
            {
                sonuc.Append(karakter);
                kelimeBasi = true;
            }
            else if (kelimeBasi)
            {
                sonuc.Append(char.ToUpper(karakter, Turkce));
                kelimeBasi = false;
            }
            else
            {
                sonuc.Append(karakter);
            }
        }

        return sonuc.ToString();
    }

    public static string SlugYap(this string metin, int? maksimumUzunluk = null)
    {
        ArgumentNullException.ThrowIfNull(metin);
        if (maksimumUzunluk is int sinir)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(sinir, nameof(maksimumUzunluk));
        }

        string kucukHarfli = metin.TurkceKucukHarf();
        var sonuc = new StringBuilder(kucukHarfli.Length);
        bool sonEklenenTire = true;

        foreach (char karakter in kucukHarfli)
        {
            char harf = Esleme.TryGetValue(karakter, out char karsilik) ? karsilik : karakter;

            if (char.IsAsciiLetterLower(harf) || char.IsAsciiDigit(harf))
            {
                sonuc.Append(harf);
                sonEklenenTire = false;
            }
            else if (!sonEklenenTire)
            {
                sonuc.Append('-');
                sonEklenenTire = true;
            }
        }

        SondakiTireyiSil(sonuc);

        if (maksimumUzunluk is int uzunluk && sonuc.Length > uzunluk)
        {
            sonuc.Length = uzunluk;
            SondakiTireyiSil(sonuc);
        }

        return sonuc.ToString();
    }

    private static void SondakiTireyiSil(StringBuilder sonuc)
    {
        if (sonuc.Length > 0 && sonuc[^1] == '-')
        {
            sonuc.Length--;
        }
    }
}
