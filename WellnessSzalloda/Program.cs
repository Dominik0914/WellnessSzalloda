using WellnessSzalloda;
List<Foglalas> jelen = new List<Foglalas>();
foreach(var sor in File.ReadAllLines("foglalasok.txt").Skip(1))
{
    jelen.Add(new Foglalas(sor));
}
Console.WriteLine("Adatok beolvasása a foglalasok.txt fájlból...");
Console.WriteLine("\nRögzített szállodai foglalások:");
foreach(var szoveg in jelen)
{
    Console.WriteLine(szoveg);
}
Console.WriteLine("\nÖsszesített statisztika:");
Console.WriteLine($"Szálloda teljes bevétele: {jelen.Sum(a=>a.FizetendoOsszeg())} Ft");
Console.WriteLine($"Legrövidebb tartózkodás: {jelen.Min(a=>a.EjszakakSzama)} éjszaka, leghosszabb tartózkodás: {jelen.Max(a=>a.EjszakakSzama)} éjszaka");
Console.WriteLine($"Átlagos tartózkodási idő: {jelen.Average(a=>a.EjszakakSzama):f1} éjszaka");
var leg = jelen.MaxBy(a => a.FizetendoOsszeg());
Console.WriteLine($"Legtöbbet fizető vendég: {leg.VendegNev}({leg.FizetendoOsszeg()} Ft)");
Console.WriteLine($"Wellness csomagos foglalások száma: {jelen.Count(a=>a.WellnessCsomag)} db");
Console.WriteLine("\nLAKOSZTALY foglalások:");
foreach (var sor in jelen)
{
    if (sor.SzobaTipus=="LAKOSZTÁLY")
    {
        Console.WriteLine($"{sor.VendegNev}({sor.EjszakakSzama} éjszaka)");
    }
}
Console.WriteLine("\nEldöntés:");
Console.WriteLine($"Volt 200 000 Ft feletti foglalás: {(jelen.Max(a=>a.FizetendoOsszeg()<=200000) ? "igen" : "nem")}");