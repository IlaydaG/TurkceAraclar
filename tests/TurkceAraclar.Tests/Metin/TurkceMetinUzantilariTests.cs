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

    [Theory]
    [InlineData("Çok Güzel Ürün!", "cok-guzel-urun")]
    [InlineData(" Merhaba Dünya ", "merhaba-dunya")]
    [InlineData("İĞNE ŞIŞ", "igne-sis")]
    [InlineData("C# ve .NET 9", "c-ve-net-9")]
    [InlineData("Ağaç---Kökü", "agac-koku")]
    [InlineData("---", "")]
    [InlineData("", "")]
    [InlineData("Kâğıt Hâlâ", "kagit-hala")]
    [InlineData("Millî Takım", "milli-takim")]
    [InlineData("Mahkûm", "mahkum")]
    public void SlugYap_Metin_UrlUyumluSlugUretir(string girdi, string beklenen)
    {
        Assert.Equal(beklenen, girdi.SlugYap());
    }

    [Theory]
    [InlineData("Çok Güzel Ürün", 9, "cok-guzel")]
    [InlineData("Çok Güzel Ürün", 4, "cok")]
    [InlineData("Çok Güzel Ürün", 100, "cok-guzel-urun")]
    [InlineData("Çok Güzel Ürün", 0, "")]
    public void SlugYap_MaksimumUzunluk_KeserVeSondaTireBirakmaz(string girdi, int maksimumUzunluk, string beklenen)
    {
        Assert.Equal(beklenen, girdi.SlugYap(maksimumUzunluk));
    }

    [Fact]
    public void SlugYap_NegatifMaksimumUzunluk_ArgumentOutOfRangeExceptionFirlatir()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => "metin".SlugYap(-1));
    }

    [Fact]
    public void SlugYap_Null_ArgumentNullExceptionFirlatir()
    {
        Assert.Throws<ArgumentNullException>(() => ((string)null!).SlugYap());
    }

    [Fact]
    public void ToUpperInvariant_TurkceIHarfi_NoktasizIUretir()
    {
        Assert.Equal("ISTANBUL", "istanbul".ToUpperInvariant());
    }
}
