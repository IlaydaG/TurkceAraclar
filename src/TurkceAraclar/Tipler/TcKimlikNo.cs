using System.Diagnostics.CodeAnalysis;
using TurkceAraclar.Dogrulama;

namespace TurkceAraclar.Tipler;

/// <summary>
/// Doğrulanmış bir T.C. kimlik numarası. Geçersiz bir değerle oluşturulamaz.
/// </summary>
/// <remarks>
/// Yalnızca <see cref="Parse"/> veya <see cref="TryParse(string?, out TcKimlikNo)"/> ile oluşturulur.
/// Aynı numaradan oluşturulan iki nesne eşittir.
/// </remarks>
/// <example>
/// <code>
/// if (TcKimlikNo.TryParse("10000000146", out var tc))
///     Console.WriteLine(tc); // 10000000146
/// </code>
/// </example>
public readonly record struct TcKimlikNo : IParsable<TcKimlikNo>
{
    private readonly string? _deger;

    private TcKimlikNo(string deger) => _deger = deger;

    /// <summary>
    /// 11 haneli numara.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Nesne <c>default</c> ile oluşturulmuşsa (Parse veya TryParse kullanılmamışsa).
    /// </exception>
    public string Deger =>
        _deger ?? throw new InvalidOperationException(
            "TcKimlikNo oluşturulmamış (default). Parse veya TryParse kullanın.");

    /// <summary>
    /// Metni <see cref="TcKimlikNo"/>'ya çevirir.
    /// </summary>
    /// <param name="s">Çevrilecek numara.</param>
    /// <param name="provider">Kullanılmaz; <see cref="IParsable{TSelf}"/> sözleşmesi için vardır.</param>
    /// <returns>Doğrulanmış numara.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> <c>null</c> ise.</exception>
    /// <exception cref="FormatException"><paramref name="s"/> geçerli bir TC kimlik numarası değilse.</exception>
    public static TcKimlikNo Parse(string s, IFormatProvider? provider = null)
    {
        ArgumentNullException.ThrowIfNull(s);

        if (!TryParse(s, provider, out TcKimlikNo sonuc))
        {
            throw new FormatException("Geçerli bir TC kimlik numarası değil.");
        }

        return sonuc;
    }

    /// <summary>
    /// Metni <see cref="TcKimlikNo"/>'ya çevirmeyi dener; exception fırlatmaz.
    /// </summary>
    /// <param name="s">Çevrilecek numara. <c>null</c> olabilir.</param>
    /// <param name="provider">Kullanılmaz; <see cref="IParsable{TSelf}"/> sözleşmesi için vardır.</param>
    /// <param name="result">Başarılıysa doğrulanmış numara, değilse <c>default</c>.</param>
    /// <returns>Geçerliyse <c>true</c>, değilse <c>false</c>.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider,
                                out TcKimlikNo result)
    {
        if (TcKimlikNoDogrulayici.GecerliMi(s))
        {
            result = new TcKimlikNo(s);
            return true;
        }

        result = default;
        return false;
    }

    /// <summary>
    /// Metni <see cref="TcKimlikNo"/>'ya çevirmeyi dener; exception fırlatmaz.
    /// </summary>
    /// <param name="s">Çevrilecek numara. <c>null</c> olabilir.</param>
    /// <param name="result">Başarılıysa doğrulanmış numara, değilse <c>default</c>.</param>
    /// <returns>Geçerliyse <c>true</c>, değilse <c>false</c>.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out TcKimlikNo result)
        => TryParse(s, null, out result);

    /// <summary>
    /// 11 haneli numarayı döner.
    /// </summary>
    /// <returns><see cref="Deger"/> ile aynı.</returns>
    public override string ToString() => Deger;
}
