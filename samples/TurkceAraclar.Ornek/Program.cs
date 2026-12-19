using TurkceAraclar.Dogrulama;
using TurkceAraclar.Metin;

Console.WriteLine("--- TC kimlik no ---");
Console.WriteLine($"10000000146 -> {TcKimlikNoDogrulayici.GecerliMi("10000000146")}");
Console.WriteLine($"10000000147 -> {TcKimlikNoDogrulayici.GecerliMi("10000000147")}");

Console.WriteLine("--- Türkçe harf ---");
Console.WriteLine($"istanbul.ToUpperInvariant() -> {"istanbul".ToUpperInvariant()}");
Console.WriteLine($"istanbul.TurkceBuyukHarf()  -> {"istanbul".TurkceBuyukHarf()}");
Console.WriteLine($"IŞIK.TurkceKucukHarf()      -> {"IŞIK".TurkceKucukHarf()}");
Console.WriteLine($"ankara ve izmir             -> {"ankara ve izmir".BasHarfleriBuyut()}");
