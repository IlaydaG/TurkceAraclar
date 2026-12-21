using System.Diagnostics.CodeAnalysis;
using TurkceAraclar.Dogrulama;

namespace TurkceAraclar.Tipler;

public readonly record struct TcKimlikNo : IParsable<TcKimlikNo>
{
    private readonly string? _deger;

    private TcKimlikNo(string deger) => _deger = deger;

    public string Deger =>
        _deger ?? throw new InvalidOperationException(
            "TcKimlikNo oluşturulmamış (default). Parse veya TryParse kullanın.");

    public static TcKimlikNo Parse(string s, IFormatProvider? provider = null)
    {
        ArgumentNullException.ThrowIfNull(s);

        if (!TryParse(s, provider, out TcKimlikNo sonuc))
        {
            throw new FormatException("Geçerli bir TC kimlik numarası değil.");
        }

        return sonuc;
    }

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

    public static bool TryParse([NotNullWhen(true)] string? s, out TcKimlikNo result)
        => TryParse(s, null, out result);

    public override string ToString() => Deger;
}
