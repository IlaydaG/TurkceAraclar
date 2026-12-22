namespace TurkceAraclar.Sayilar;

/// <summary>
/// Sayıları ve para tutarlarını Türkçe yazıya çevirir.
/// </summary>
public static class SayiYazi
{
    private static readonly string[] Birler =
        ["", "bir", "iki", "üç", "dört", "beş", "altı", "yedi", "sekiz", "dokuz"];

    private static readonly string[] Onlar =
        ["", "on", "yirmi", "otuz", "kırk", "elli", "altmış", "yetmiş", "seksen", "doksan"];

    private static readonly string[] Olcekler =
        ["", "bin", "milyon", "milyar", "trilyon", "katrilyon", "kentilyon"];

    /// <summary>
    /// Bir tam sayıyı Türkçe yazıya çevirir.
    /// </summary>
    /// <remarks>
    /// <see cref="long"/> aralığının tamamını destekler (<see cref="long.MinValue"/> dahil).
    /// Negatif sayılar "eksi" ile başlar.
    /// </remarks>
    /// <param name="sayi">Çevrilecek sayı.</param>
    /// <returns>Kelimeler arasında tek boşluk olan Türkçe yazı.</returns>
    /// <example>
    /// <code>
    /// SayiYazi.Cevir(1250);  // "bin iki yüz elli"
    /// SayiYazi.Cevir(-5);    // "eksi beş"
    /// </code>
    /// </example>
    public static string Cevir(long sayi)
    {
        if (sayi == 0)
        {
            return "sıfır";
        }

        var kelimeler = new List<string>();

        if (sayi < 0)
        {
            kelimeler.Add("eksi");
        }

        ulong mutlak = sayi < 0 ? (ulong)(-(sayi + 1)) + 1 : (ulong)sayi;

        var gruplar = new List<int>();
        while (mutlak > 0)
        {
            gruplar.Add((int)(mutlak % 1000));
            mutlak /= 1000;
        }

        for (int i = gruplar.Count - 1; i >= 0; i--)
        {
            int grup = gruplar[i];

            if (grup == 0)
            {
                continue;
            }

            if (i == 1 && grup == 1)
            {
                kelimeler.Add("bin");
                continue;
            }

            UcBasamak(grup, kelimeler);

            if (i > 0)
            {
                kelimeler.Add(Olcekler[i]);
            }
        }

        return string.Join(" ", kelimeler);
    }

    /// <summary>
    /// Bir para tutarını lira ve kuruş olarak Türkçe yazıya çevirir.
    /// </summary>
    /// <remarks>
    /// Kuruş 2 haneye yuvarlanır (5 ve üstü yukarı). Lira 0 ise yalnızca kuruş, kuruş 0 ise
    /// yalnızca lira yazılır; ikisi de 0 ise "sıfır lira" döner.
    /// </remarks>
    /// <param name="tutar">Çevrilecek tutar. Negatif olamaz.</param>
    /// <returns>Örneğin "on iki lira elli kuruş".</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="tutar"/> negatifse.</exception>
    /// <example>
    /// <code>SayiYazi.ParaCevir(12.50m); // "on iki lira elli kuruş"</code>
    /// </example>
    public static string ParaCevir(decimal tutar)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(tutar);

        decimal yuvarlanmis = Math.Round(tutar, 2, MidpointRounding.AwayFromZero);
        long lira = (long)decimal.Truncate(yuvarlanmis);
        int kurus = (int)((yuvarlanmis - lira) * 100);

        if (lira == 0 && kurus == 0)
        {
            return "sıfır lira";
        }

        var parcalar = new List<string>();

        if (lira > 0)
        {
            parcalar.Add($"{Cevir(lira)} lira");
        }

        if (kurus > 0)
        {
            parcalar.Add($"{Cevir(kurus)} kuruş");
        }

        return string.Join(" ", parcalar);
    }

    private static void UcBasamak(int sayi, List<string> kelimeler)
    {
        int yuzler = sayi / 100;
        int onlar = sayi / 10 % 10;
        int birler = sayi % 10;

        if (yuzler > 1)
        {
            kelimeler.Add(Birler[yuzler]);
        }

        if (yuzler > 0)
        {
            kelimeler.Add("yüz");
        }

        if (onlar > 0)
        {
            kelimeler.Add(Onlar[onlar]);
        }

        if (birler > 0)
        {
            kelimeler.Add(Birler[birler]);
        }
    }
}
