using TurkceAraclar.Tipler;

namespace TurkceAraclar.Tests.Tipler;

public class GenericParseTests
{
    private static T Oku<T>(string s) where T : IParsable<T> => T.Parse(s, null);

    [Fact]
    public void GenericParse_HerIkiTipteCalisir()
    {
        TcKimlikNo tc = Oku<TcKimlikNo>("10000000146");
        Iban iban = Oku<Iban>("TR330006100519786457841326");
        int sayi = Oku<int>("42");

        Assert.Equal("10000000146", tc.Deger);
        Assert.Equal("TR330006100519786457841326", iban.Deger);
        Assert.Equal(42, sayi);
    }
}
