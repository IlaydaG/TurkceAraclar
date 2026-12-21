using System.Diagnostics.CodeAnalysis;

namespace TurkceAraclar.Dogrulama;

public static class TcKimlikNoDogrulayici
{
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
