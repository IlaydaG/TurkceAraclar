using System.Globalization;
using System.Text;

namespace TurkceAraclar.Metin;

/// <summary>
/// <see cref="string"/> için Türkçe kurallarına uygun extension method'lar.
/// </summary>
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
        ['â'] = 'a',
        ['î'] = 'i',
        ['û'] = 'u',
    };

    /// <summary>
    /// Metni Türkçe kurallarına göre büyük harfe çevirir (i → İ, ı → I).
    /// </summary>
    /// <remarks>
    /// Bilgisayarın dil ayarından bağımsızdır; her zaman tr-TR kültürünü kullanır.
    /// </remarks>
    /// <param name="metin">Çevrilecek metin.</param>
    /// <returns>Büyük harfli metin.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="metin"/> <c>null</c> ise.</exception>
    /// <example>
    /// <code>"istanbul".TurkceBuyukHarf(); // "İSTANBUL"</code>
    /// </example>
    public static string TurkceBuyukHarf(this string metin)
    {
        ArgumentNullException.ThrowIfNull(metin);
        return metin.ToUpper(Turkce);
    }

    /// <summary>
    /// Metni Türkçe kurallarına göre küçük harfe çevirir (I → ı, İ → i).
    /// </summary>
    /// <param name="metin">Çevrilecek metin.</param>
    /// <returns>Küçük harfli metin.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="metin"/> <c>null</c> ise.</exception>
    /// <example>
    /// <code>"IŞIK".TurkceKucukHarf(); // "ışık"</code>
    /// </example>
    public static string TurkceKucukHarf(this string metin)
    {
        ArgumentNullException.ThrowIfNull(metin);
        return metin.ToLower(Turkce);
    }

    /// <summary>
    /// Her kelimenin ilk harfini Türkçe kurallarına göre büyütür.
    /// </summary>
    /// <remarks>
    /// Boşluktan sonra gelen her karakter kelime başı sayılır. Diğer harflere ve boşluklara dokunulmaz.
    /// </remarks>
    /// <param name="metin">Çevrilecek metin.</param>
    /// <returns>Kelimelerinin baş harfi büyük metin.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="metin"/> <c>null</c> ise.</exception>
    /// <example>
    /// <code>"ankara ve izmir".BasHarfleriBuyut(); // "Ankara Ve İzmir"</code>
    /// </example>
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

    /// <summary>
    /// Metinden URL'de kullanılabilecek bir slug üretir.
    /// </summary>
    /// <remarks>
    /// Türkçe küçük harfe çevirir, Türkçe karakterleri eşler (ç→c, ğ→g, ı→i, ö→o, ş→s, ü→u, â→a, î→i, û→u),
    /// harf ve rakam dışındaki her şeyi tireye çevirir; art arda gelen tireleri birleştirir,
    /// baştaki ve sondaki tireleri siler.
    /// </remarks>
    /// <param name="metin">Slug'a çevrilecek metin.</param>
    /// <param name="maksimumUzunluk">
    /// İsteğe bağlı en fazla karakter sayısı. Kesilen slug'ın sonunda tire bırakılmaz.
    /// </param>
    /// <returns>Yalnızca a-z, 0-9 ve tire içeren slug. Boş olabilir.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="metin"/> <c>null</c> ise.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maksimumUzunluk"/> negatifse.</exception>
    /// <example>
    /// <code>
    /// "Çok Güzel Ürün!".SlugYap();   // "cok-guzel-urun"
    /// "Çok Güzel Ürün".SlugYap(9);   // "cok-guzel"
    /// </code>
    /// </example>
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
