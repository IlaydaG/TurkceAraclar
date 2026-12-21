using TurkceAraclar.Dogrulama;
using TurkceAraclar.Metin;
using TurkceAraclar.Tipler;

Console.WriteLine("--- TC kimlik no ---");
Console.WriteLine($"10000000146 -> {TcKimlikNoDogrulayici.GecerliMi("10000000146")}");
Console.WriteLine($"10000000147 -> {TcKimlikNoDogrulayici.GecerliMi("10000000147")}");

Console.WriteLine("--- IBAN ---");
Console.WriteLine($"TR33 0006 1005 1978 6457 8413 26 -> {IbanDogrulayici.GecerliMi("TR33 0006 1005 1978 6457 8413 26")}");
Console.WriteLine($"TR330006100519786457841327       -> {IbanDogrulayici.GecerliMi("TR330006100519786457841327")}");

Console.WriteLine("--- Türkçe harf ---");
Console.WriteLine($"istanbul.ToUpperInvariant() -> {"istanbul".ToUpperInvariant()}");
Console.WriteLine($"istanbul.TurkceBuyukHarf()  -> {"istanbul".TurkceBuyukHarf()}");
Console.WriteLine($"IŞIK.TurkceKucukHarf()      -> {"IŞIK".TurkceKucukHarf()}");
Console.WriteLine($"ankara ve izmir             -> {"ankara ve izmir".BasHarfleriBuyut()}");

Console.WriteLine("--- Slug ---");
Console.WriteLine($"Çok Güzel Ürün!      -> {"Çok Güzel Ürün!".SlugYap()}");
Console.WriteLine($"C# ve .NET 9         -> {"C# ve .NET 9".SlugYap()}");
Console.WriteLine($"Çok Güzel Ürün (9)   -> {"Çok Güzel Ürün".SlugYap(9)}");

Console.WriteLine("--- Değer nesneleri ---");
if (TcKimlikNo.TryParse("10000000146", out var tc))
{
    Console.WriteLine($"TcKimlikNo -> {tc}");
}

var iban = Iban.Parse("tr330006100519786457841326");
Console.WriteLine($"Iban.Deger -> {iban.Deger}");
Console.WriteLine($"Iban       -> {iban}");
