using TurkceAraclar.Dogrulama;

namespace TurkceAraclar.Tests.Dogrulama;

public class TcKimlikNoDogrulayiciTests
{
    [Theory]
    [InlineData("10000000146")]
    [InlineData("12345678950")]
    [InlineData("98765432150")]
    [InlineData("19090909018")]
    public void GecerliMi_GecerliNumara_TrueDoner(string tcNo)
    {
        Assert.True(TcKimlikNoDogrulayici.GecerliMi(tcNo));
    }

    [Theory]
    [InlineData("")]
    [InlineData("1000000014")]
    [InlineData("100000001460")]
    [InlineData("1000000014a")]
    [InlineData("01234567890")]
    [InlineData("10000000156")]
    [InlineData("10000000147")]
    [InlineData(" 10000000146")]
    public void GecerliMi_GecersizNumara_FalseDoner(string tcNo)
    {
        Assert.False(TcKimlikNoDogrulayici.GecerliMi(tcNo));
    }

    [Fact]
    public void GecerliMi_Null_FalseDoner()
    {
        Assert.False(TcKimlikNoDogrulayici.GecerliMi(null));
    }
}
