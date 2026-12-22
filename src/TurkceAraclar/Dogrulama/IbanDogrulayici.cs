using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace TurkceAraclar.Dogrulama;

/// <summary>
/// Türkiye IBAN doğrulama işlemleri.
/// </summary>
public static class IbanDogrulayici
{
    private const int TurkiyeIbanUzunlugu = 26;

    /// <summary>
    /// Verilen metnin geçerli bir Türkiye IBAN'ı olup olmadığını kontrol eder.
    /// </summary>
    /// <remarks>
    /// Boşluklar yok sayılır, küçük harf kabul edilir. "TR" ile başlamalı, 26 karakter olmalı
    /// ve mod 97 kontrolünden geçmelidir.
    /// </remarks>
    /// <param name="iban">Kontrol edilecek IBAN. <c>null</c> olabilir.</param>
    /// <returns>Geçerliyse <c>true</c>, değilse (veya <c>null</c> ise) <c>false</c>.</returns>
    /// <example>
    /// <code>IbanDogrulayici.GecerliMi("TR33 0006 1005 1978 6457 8413 26"); // true</code>
    /// </example>
    public static bool GecerliMi([NotNullWhen(true)] string? iban)
    {
        if (iban is null)
        {
            return false;
        }

        string normal = Normallestir(iban);

        if (normal.Length != TurkiyeIbanUzunlugu || !normal.StartsWith("TR", StringComparison.Ordinal))
        {
            return false;
        }

        for (int i = 2; i < normal.Length; i++)
        {
            if (!char.IsAsciiDigit(normal[i]))
            {
                return false;
            }
        }

        return Mod97(normal) == 1;
    }

    internal static string Normallestir(string iban)
    {
        var sonuc = new StringBuilder(iban.Length);

        foreach (char karakter in iban)
        {
            if (!char.IsWhiteSpace(karakter))
            {
                sonuc.Append(char.ToUpperInvariant(karakter));
            }
        }

        return sonuc.ToString();
    }

    private static int Mod97(string iban)
    {
        int kalan = 0;

        for (int i = 0; i < iban.Length; i++)
        {
            char karakter = iban[(i + 4) % iban.Length];

            if (char.IsAsciiDigit(karakter))
            {
                kalan = (kalan * 10 + (karakter - '0')) % 97;
            }
            else
            {
                int deger = karakter - 'A' + 10;
                kalan = (kalan * 10 + deger / 10) % 97;
                kalan = (kalan * 10 + deger % 10) % 97;
            }
        }

        return kalan;
    }
}
