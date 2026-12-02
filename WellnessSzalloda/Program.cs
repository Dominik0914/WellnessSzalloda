using WellnessSzalloda;
List<Foglalas> jelen = new List<Foglalas>();
foreach(var sor in File.ReadAllLines("foglalasok.txt").Skip(1))
{
    jelen.Add(new Foglalas(sor));
}
