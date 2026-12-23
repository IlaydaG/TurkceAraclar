using System.Diagnostics.CodeAnalysis;
using TurkceAraclar.Dogrulama;

namespace TurkceAraclar.Tipler;

/// <summary>
/// Doğrulanmış bir Türkiye IBAN'ı. Geçersiz bir değerle oluşturulamaz.
/// </summary>
/// <remarks>
/// Yalnızca <see cref="Parse"/> veya <see cref="TryParse(string?, out Iban)"/> ile oluşturulur.
/// Boşluklu ve bitişik yazılmış aynı IBAN'dan oluşturulan iki nesne eşittir.
/// </remarks>
/// <example>
/// <code>
/// var iban = Iban.Parse("tr330006100519786457841326");
/// iban.Deger;       // "TR330006100519786457841326"
/// iban.ToString();  // "TR33 0006 1005 1978 6457 8413 26"
/// </code>
/// </example>
public readonly record struct Iban : IParsable<Iban>
{
    private readonly string? _deger;

    private Iban(string deger) => _deger = deger;

    /// <summary>
    /// Boşluksuz, büyük harfli 26 karakterlik IBAN.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Nesne <c>default</c> ile oluşturulmuşsa (Parse veya TryParse kullanılmamışsa).
    /// </exception>
    public string Deger =>
        _deger ?? throw new InvalidOperationException(
            "Iban oluşturulmamış (default). Parse veya TryParse kullanın.");

    /// <summary>
    /// IBAN'daki 5 haneli banka kodu ("TR" ve 2 kontrol hanesinden sonraki 5 hane).
    /// </summary>
    /// <example>
    /// <code>Iban.Parse("TR33 0006 1005 1978 6457 8413 26").BankaKodu; // "00061"</code>
    /// </example>
    /// <exception cref="InvalidOperationException">
    /// Nesne <c>default</c> ile oluşturulmuşsa (Parse veya TryParse kullanılmamışsa).
    /// </exception>
    public string BankaKodu => Deger[4..9];

    /// <summary>
    /// Metni <see cref="Iban"/>'a çevirir. Boşluklar ve küçük harf kabul edilir.
    /// </summary>
    /// <param name="s">Çevrilecek IBAN.</param>
    /// <param name="provider">Kullanılmaz; <see cref="IParsable{TSelf}"/> sözleşmesi için vardır.</param>
    /// <returns>Doğrulanmış IBAN.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> <c>null</c> ise.</exception>
    /// <exception cref="FormatException"><paramref name="s"/> geçerli bir Türkiye IBAN'ı değilse.</exception>
    public static Iban Parse(string s, IFormatProvider? provider = null)
    {
        ArgumentNullException.ThrowIfNull(s);

        if (!TryParse(s, provider, out Iban sonuc))
        {
            throw new FormatException("Geçerli bir Türkiye IBAN'ı değil.");
        }

        return sonuc;
    }

    /// <summary>
    /// Metni <see cref="Iban"/>'a çevirmeyi dener; exception fırlatmaz.
    /// </summary>
    /// <param name="s">Çevrilecek IBAN. <c>null</c> olabilir.</param>
    /// <param name="provider">Kullanılmaz; <see cref="IParsable{TSelf}"/> sözleşmesi için vardır.</param>
    /// <param name="result">Başarılıysa doğrulanmış IBAN, değilse <c>default</c>.</param>
    /// <returns>Geçerliyse <c>true</c>, değilse <c>false</c>.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider,
                                out Iban result)
    {
        if (IbanDogrulayici.GecerliMi(s))
        {
            result = new Iban(IbanDogrulayici.Normallestir(s));
            return true;
        }

        result = default;
        return false;
    }

    /// <summary>
    /// Metni <see cref="Iban"/>'a çevirmeyi dener; exception fırlatmaz.
    /// </summary>
    /// <param name="s">Çevrilecek IBAN. <c>null</c> olabilir.</param>
    /// <param name="result">Başarılıysa doğrulanmış IBAN, değilse <c>default</c>.</param>
    /// <returns>Geçerliyse <c>true</c>, değilse <c>false</c>.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out Iban result)
        => TryParse(s, null, out result);

    /// <summary>
    /// IBAN'ı 4'lü gruplar halinde döner.
    /// </summary>
    /// <returns>Örneğin "TR33 0006 1005 1978 6457 8413 26".</returns>
    public override string ToString()
        => string.Join(" ", Deger.Chunk(4).Select(grup => new string(grup)));
}
