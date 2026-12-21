using TurkceAraclar.Dogrulama;

namespace TurkceAraclar.Tests.Dogrulama;

public class IbanDogrulayiciTests
{
    [Theory]
    [InlineData("TR330006100519786457841326")]
    [InlineData("TR33 0006 1005 1978 6457 8413 26")]
    [InlineData("tr330006100519786457841326")]
    public void GecerliMi_GecerliIban_TrueDoner(string iban)
    {
        Assert.True(IbanDogrulayici.GecerliMi(iban));
    }

    [Theory]
    [InlineData("TR330006100519786457841327")]
    [InlineData("TR33000610051978645784132")]
    [InlineData("DE330006100519786457841326")]
    [InlineData("TR3300061005A9786457841326")]
    [InlineData("")]
    public void GecerliMi_GecersizIban_FalseDoner(string iban)
    {
        Assert.False(IbanDogrulayici.GecerliMi(iban));
    }

    [Fact]
    public void GecerliMi_Null_FalseDoner()
    {
        Assert.False(IbanDogrulayici.GecerliMi(null));
    }
}
