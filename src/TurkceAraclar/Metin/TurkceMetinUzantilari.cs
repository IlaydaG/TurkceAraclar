using System.Globalization;
using System.Text;

namespace TurkceAraclar.Metin;

public static class TurkceMetinUzantilari
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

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
}
