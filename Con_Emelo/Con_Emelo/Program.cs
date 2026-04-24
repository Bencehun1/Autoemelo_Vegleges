namespace autokmozgasa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. feladat
            List<Jeladas> adatok = new List<Jeladas>();
            try
            {
                foreach (var sor in File.ReadAllLines("jeladas.txt"))
                {
                    var s = sor.Split('\t');
                    adatok.Add(new Jeladas
                    {
                        Rendszam = s[0],
                        Ora = int.Parse(s[1]),
                        Perc = int.Parse(s[2]),
                        Sebesseg = int.Parse(s[3])
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba a fájl beolvasásakor: " + ex.Message);
                return;
            }

            // 2. feladat
            Console.WriteLine("2. feladat:");
            var utolso = adatok.Last();
            Console.WriteLine($"Az utolsó jeladás időpontja {utolso.Ora}:{utolso.Perc}, a jármű rendszáma {utolso.Rendszam}");

            // 3. feladat
            Console.WriteLine("\n3. feladat:");
            string elsoRendszam = adatok.First().Rendszam;
            var elsoJarmuIdopontok = adatok
                .Where(x => x.Rendszam == elsoRendszam)
                .Select(x => $"{x.Ora}:{x.Perc}");
            Console.WriteLine($"Az első jármű: {elsoRendszam}");
            Console.WriteLine($"Jeladásainak időpontjai: {string.Join(" ", elsoJarmuIdopontok)}");

            // 4. feladat
            Console.WriteLine("\n4. feladat:");
            Console.Write("Kérem, adja meg az órát: ");
            int bevOra = int.Parse(Console.ReadLine());
            Console.Write("Kérem, adja meg a percet: ");
            int bevPerc = int.Parse(Console.ReadLine());
            int darab = adatok.Count(x => x.Ora == bevOra && x.Perc == bevPerc);
            Console.WriteLine($"A jeladások száma: {darab}");

            // 5. feladat
            Console.WriteLine("\n5. feladat:");
            int maxSeb = adatok.Max(x => x.Sebesseg);
            var leggyorsabbak = adatok
                .Where(x => x.Sebesseg == maxSeb)
                .Select(x => x.Rendszam);
            Console.WriteLine($"A legnagyobb sebesség km/h: {maxSeb}");
            Console.WriteLine($"A járművek: {string.Join(" ", leggyorsabbak)}");

            // 6. feladat
            Console.WriteLine("\n6. feladat:");
            Console.Write("Kérem, adja meg a rendszámot: ");
            string bevRendszam = Console.ReadLine();
            var jarmuAdatok = adatok.Where(x => x.Rendszam == bevRendszam).ToList();

            if (jarmuAdatok.Count == 0)
            {
                Console.WriteLine("Nincs ilyen rendszámú jármű az adatok között!");
            }
            else
            {
                double tavolsag = 0.0;
                for (int i = 0; i < jarmuAdatok.Count; i++)
                {

                    Console.WriteLine($"{jarmuAdatok[i].Ora}:{jarmuAdatok[i].Perc} {tavolsag:F1} km");


                    if (i < jarmuAdatok.Count - 1)
                    {
                        double idokulonbsegPerc = jarmuAdatok[i + 1].OsszPerc - jarmuAdatok[i].OsszPerc;

                        tavolsag += jarmuAdatok[i].Sebesseg * (idokulonbsegPerc / 60.0);
                    }
                }
            }

            // 7. feladat
            List<string> kimenet = new List<string>();
            var rendszamok = adatok.Select(x => x.Rendszam).Distinct();

            foreach (var rsz in rendszamok)
            {
                var autoJeladasai = adatok.Where(x => x.Rendszam == rsz);
                var elsoJel = autoJeladasai.First();
                var utolsoJel = autoJeladasai.Last();
                kimenet.Add($"{rsz} {elsoJel.Ora} {elsoJel.Perc} {utolsoJel.Ora} {utolsoJel.Perc}");
            }
            File.WriteAllLines("ido.txt", kimenet);

            Console.WriteLine("\n7. feladat: Az ido.txt fájl elkészült.");
        }
    }
}