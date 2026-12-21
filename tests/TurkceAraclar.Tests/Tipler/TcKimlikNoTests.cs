using TurkceAraclar.Tipler;

namespace TurkceAraclar.Tests.Tipler;

public class TcKimlikNoTests
{
    [Fact]
    public void Parse_GecerliNumara_DegeriTutar()
    {
        TcKimlikNo tc = TcKimlikNo.Parse("10000000146");

        Assert.Equal("10000000146", tc.Deger);
    }

    [Fact]
    public void Parse_GecersizNumara_FormatExceptionFirlatir()
    {
        Assert.Throws<FormatException>(() => TcKimlikNo.Parse("10000000147"));
    }

    [Fact]
    public void Parse_Null_ArgumentNullExceptionFirlatir()
    {
        Assert.Throws<ArgumentNullException>(() => TcKimlikNo.Parse(null!));
    }

    [Fact]
    public void TryParse_GecerliNumara_TrueDonerVeSonucuDoldurur()
    {
        bool basarili = TcKimlikNo.TryParse("10000000146", out TcKimlikNo tc);

        Assert.True(basarili);
        Assert.Equal("10000000146", tc.Deger);
    }

    [Theory]
    [InlineData("10000000147")]
    [InlineData("")]
    [InlineData(null)]
    public void TryParse_GecersizNumara_FalseDoner(string? girdi)
    {
        Assert.False(TcKimlikNo.TryParse(girdi, out _));
    }

    [Fact]
    public void AyniNumara_IkiNesneEsittir()
    {
        TcKimlikNo a = TcKimlikNo.Parse("10000000146");
        TcKimlikNo b = TcKimlikNo.Parse("10000000146");

        Assert.Equal(a, b);
        Assert.True(a == b);
    }

    [Fact]
    public void FarkliNumara_IkiNesneEsitDegildir()
    {
        Assert.NotEqual(TcKimlikNo.Parse("10000000146"), TcKimlikNo.Parse("12345678950"));
    }

    [Fact]
    public void ToString_NumarayiDoner()
    {
        Assert.Equal("10000000146", TcKimlikNo.Parse("10000000146").ToString());
    }

    [Fact]
    public void Default_DegerOkununca_InvalidOperationExceptionFirlatir()
    {
        TcKimlikNo bos = default;

        Assert.Throws<InvalidOperationException>(() => bos.Deger);
    }
}
