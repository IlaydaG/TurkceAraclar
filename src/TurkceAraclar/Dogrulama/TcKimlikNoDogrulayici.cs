using System.Diagnostics.CodeAnalysis;

namespace TurkceAraclar.Dogrulama;

/// <summary>
/// T.C. kimlik numarası doğrulama işlemleri.
/// </summary>
public static class TcKimlikNoDogrulayici
{
    /// <summary>
    /// Verilen metnin geçerli bir TC kimlik numarası olup olmadığını kontrol eder.
    /// </summary>
    /// <remarks>
    /// 11 haneli olmalı, yalnızca rakam içermeli, 0 ile başlamamalı; 10. ve 11. haneler
    /// kontrol hanesi kurallarına uymalıdır. Boşluk ve başka karakterler kabul edilmez.
    /// </remarks>
    /// <param name="tcNo">Kontrol edilecek numara. <c>null</c> olabilir.</param>
    /// <returns>Geçerliyse <c>true</c>, değilse (veya <c>null</c> ise) <c>false</c>.</returns>
    /// <example>
    /// <code>TcKimlikNoDogrulayici.GecerliMi("10000000146"); // true</code>
    /// </example>
    public static bool GecerliMi([NotNullWhen(true)] string? tcNo)
    {
        if (tcNo is null || tcNo.Length != 11)
        {
            return false;
        }

        foreach (char karakter in tcNo)
        {
            if (!char.IsAsciiDigit(karakter))
            {
                return false;
            }
        }

        if (tcNo[0] == '0')
        {
            return false;
        }

        int[] haneler = new int[11];
        for (int i = 0; i < 11; i++)
        {
            haneler[i] = tcNo[i] - '0';
        }

        int tekToplam = haneler[0] + haneler[2] + haneler[4] + haneler[6] + haneler[8];
        int ciftToplam = haneler[1] + haneler[3] + haneler[5] + haneler[7];
        int fark = tekToplam * 7 - ciftToplam;
        int onuncuHane = ((fark % 10) + 10) % 10;

        if (haneler[9] != onuncuHane)
        {
            return false;
        }

        int ilkOnToplam = 0;
        for (int i = 0; i < 10; i++)
        {
            ilkOnToplam += haneler[i];
        }

        return haneler[10] == ilkOnToplam % 10;
    }
}
