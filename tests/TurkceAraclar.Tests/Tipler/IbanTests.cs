using TurkceAraclar.Tipler;

namespace TurkceAraclar.Tests.Tipler;

public class IbanTests
{
    [Theory]
    [InlineData("TR330006100519786457841326")]
    [InlineData("TR33 0006 1005 1978 6457 8413 26")]
    [InlineData("tr33 0006 1005 1978 6457 8413 26")]
    public void Parse_GecerliIban_NormallesmisDegeriTutar(string girdi)
    {
        Iban iban = Iban.Parse(girdi);

        Assert.Equal("TR330006100519786457841326", iban.Deger);
    }

    [Fact]
    public void Parse_GecersizIban_FormatExceptionFirlatir()
    {
        Assert.Throws<FormatException>(() => Iban.Parse("TR330006100519786457841327"));
    }

    [Fact]
    public void Parse_Null_ArgumentNullExceptionFirlatir()
    {
        Assert.Throws<ArgumentNullException>(() => Iban.Parse(null!));
    }

    [Theory]
    [InlineData("TR330006100519786457841327")]
    [InlineData("")]
    [InlineData(null)]
    public void TryParse_GecersizIban_FalseDoner(string? girdi)
    {
        Assert.False(Iban.TryParse(girdi, out _));
    }

    [Fact]
    public void BoslukluVeBitisikYazim_IkiNesneEsittir()
    {
        Iban bosluklu = Iban.Parse("TR33 0006 1005 1978 6457 8413 26");
        Iban bitisik = Iban.Parse("TR330006100519786457841326");

        Assert.Equal(bosluklu, bitisik);
    }

    [Fact]
    public void ToString_DortluGruplarHalindeDoner()
    {
        Iban iban = Iban.Parse("TR330006100519786457841326");

        Assert.Equal("TR33 0006 1005 1978 6457 8413 26", iban.ToString());
    }

    [Fact]
    public void BankaKodu_TrVeKontrolHanelerindenSonrakiBesHaneyiDoner()
    {
        Iban iban = Iban.Parse("TR33 0006 1005 1978 6457 8413 26");

        Assert.Equal("00061", iban.BankaKodu);
    }

    [Fact]
    public void Default_DegerOkununca_InvalidOperationExceptionFirlatir()
    {
        Iban bos = default;

        Assert.Throws<InvalidOperationException>(() => bos.Deger);
    }
}
