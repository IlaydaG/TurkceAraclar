using TurkceAraclar.Metin;

namespace TurkceAraclar.Tests.Metin;

public class TurkceMetinUzantilariTests
{
    [Theory]
    [InlineData("istanbul", "İSTANBUL")]
    [InlineData("ılık iğne", "ILIK İĞNE")]
    [InlineData("", "")]
    public void TurkceBuyukHarf_Metin_TurkceKuralaGoreBuyutur(string girdi, string beklenen)
    {
        Assert.Equal(beklenen, girdi.TurkceBuyukHarf());
    }

    [Theory]
    [InlineData("IŞIK", "ışık")]
    [InlineData("İZMİR", "izmir")]
    public void TurkceKucukHarf_Metin_TurkceKuralaGoreKucultur(string girdi, string beklenen)
    {
        Assert.Equal(beklenen, girdi.TurkceKucukHarf());
    }

    [Theory]
    [InlineData("ankara ve izmir", "Ankara Ve İzmir")]
    [InlineData(" çok boşluk ", " Çok Boşluk ")]
    public void BasHarfleriBuyut_Metin_HerKelimeninIlkHarfiniBuyutur(string girdi, string beklenen)
    {
        Assert.Equal(beklenen, girdi.BasHarfleriBuyut());
    }

    [Fact]
    public void TurkceBuyukHarf_Null_ArgumentNullExceptionFirlatir()
    {
        Assert.Throws<ArgumentNullException>(() => ((string)null!).TurkceBuyukHarf());
    }

    [Fact]
    public void TurkceKucukHarf_Null_ArgumentNullExceptionFirlatir()
    {
        Assert.Throws<ArgumentNullException>(() => ((string)null!).TurkceKucukHarf());
    }

    [Fact]
    public void BasHarfleriBuyut_Null_ArgumentNullExceptionFirlatir()
    {
        Assert.Throws<ArgumentNullException>(() => ((string)null!).BasHarfleriBuyut());
    }

    [Fact]
    public void ToUpperInvariant_TurkceIHarfi_NoktasizIUretir()
    {
        Assert.Equal("ISTANBUL", "istanbul".ToUpperInvariant());
    }
}
