using System.Diagnostics.CodeAnalysis;
using TurkceAraclar.Dogrulama;

namespace TurkceAraclar.Tipler;

public readonly record struct Iban : IParsable<Iban>
{
    private readonly string? _deger;

    private Iban(string deger) => _deger = deger;

    public string Deger =>
        _deger ?? throw new InvalidOperationException(
            "Iban oluşturulmamış (default). Parse veya TryParse kullanın.");

    public static Iban Parse(string s, IFormatProvider? provider = null)
    {
        ArgumentNullException.ThrowIfNull(s);

        if (!TryParse(s, provider, out Iban sonuc))
        {
            throw new FormatException("Geçerli bir Türkiye IBAN'ı değil.");
        }

        return sonuc;
    }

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

    public static bool TryParse([NotNullWhen(true)] string? s, out Iban result)
        => TryParse(s, null, out result);

    public override string ToString()
        => string.Join(" ", Deger.Chunk(4).Select(grup => new string(grup)));
}
