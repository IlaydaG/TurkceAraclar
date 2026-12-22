using TurkceAraclar.Sayilar;

namespace TurkceAraclar.Tests.Sayilar;

public class SayiYaziTests
{
    [Theory]
    [InlineData(0, "sıfır")]
    [InlineData(1, "bir")]
    [InlineData(7, "yedi")]
    [InlineData(10, "on")]
    [InlineData(11, "on bir")]
    [InlineData(19, "on dokuz")]
    [InlineData(20, "yirmi")]
    [InlineData(99, "doksan dokuz")]
    [InlineData(100, "yüz")]
    [InlineData(101, "yüz bir")]
    [InlineData(110, "yüz on")]
    [InlineData(200, "iki yüz")]
    [InlineData(999, "dokuz yüz doksan dokuz")]
    [InlineData(1_000, "bin")]
    [InlineData(1_001, "bin bir")]
    [InlineData(1_250, "bin iki yüz elli")]
    [InlineData(2_000, "iki bin")]
    [InlineData(10_000, "on bin")]
    [InlineData(11_000, "on bir bin")]
    [InlineData(100_000, "yüz bin")]
    [InlineData(101_001, "yüz bir bin bir")]
    [InlineData(1_000_000, "bir milyon")]
    [InlineData(1_001_000, "bir milyon bin")]
    [InlineData(2_000_000_000, "iki milyar")]
    [InlineData(123_456_789, "yüz yirmi üç milyon dört yüz elli altı bin yedi yüz seksen dokuz")]
    [InlineData(-5, "eksi beş")]
    [InlineData(-1_000, "eksi bin")]
    public void Cevir_Sayi_TurkceYaziyaCevirir(long sayi, string beklenen)
    {
        Assert.Equal(beklenen, SayiYazi.Cevir(sayi));
    }

    [Fact]
    public void Cevir_LongMaxValue_TurkceYaziyaCevirir()
    {
        Assert.Equal(
            "dokuz kentilyon iki yüz yirmi üç katrilyon üç yüz yetmiş iki trilyon otuz altı milyar " +
            "sekiz yüz elli dört milyon yedi yüz yetmiş beş bin sekiz yüz yedi",
            SayiYazi.Cevir(long.MaxValue));
    }

    [Fact]
    public void Cevir_LongMinValue_TasmadanTurkceYaziyaCevirir()
    {
        Assert.Equal(
            "eksi dokuz kentilyon iki yüz yirmi üç katrilyon üç yüz yetmiş iki trilyon otuz altı milyar " +
            "sekiz yüz elli dört milyon yedi yüz yetmiş beş bin sekiz yüz sekiz",
            SayiYazi.Cevir(long.MinValue));
    }

    public static TheoryData<decimal, string> ParaOrnekleri => new()
    {
        { 12.50m, "on iki lira elli kuruş" },
        { 0.05m, "beş kuruş" },
        { 1m, "bir lira" },
        { 0m, "sıfır lira" },
        { 1000.01m, "bin lira bir kuruş" },
        { 12.345m, "on iki lira otuz beş kuruş" },
        { 99.995m, "yüz lira" },
    };

    [Theory]
    [MemberData(nameof(ParaOrnekleri))]
    public void ParaCevir_Tutar_LiraVeKurusOlarakYazar(decimal tutar, string beklenen)
    {
        Assert.Equal(beklenen, SayiYazi.ParaCevir(tutar));
    }

    [Fact]
    public void ParaCevir_NegatifTutar_ArgumentOutOfRangeExceptionFirlatir()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SayiYazi.ParaCevir(-1m));
    }
}
