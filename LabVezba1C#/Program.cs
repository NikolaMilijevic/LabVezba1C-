using LabVezba1C_;
using LabVezba1C_.Exception;

class Program
{
    static void Main(string[] args)
    {
        Kompanija kompanija = new Kompanija("TechCorp d.o.o.");

        kompanija = kompanija + new WebDeveloper("Marko", "Marković", 120000,
            new List<string> { "C#", "JavaScript", "React", "SQL", "Docker", "Azure" });

        kompanija = kompanija + new WebDeveloper("Ana", "Anić", 95000,
            new List<string> { "Python", "Django", "HTML" });

        kompanija = kompanija + new QAInzenjer("Petar", "Petrović", 85000, 15);

        kompanija = kompanija + new QAInzenjer("Jelena", "Jovanović", 78000, 8);

        kompanija = kompanija + new DevOpsInzenjer("Stefan", "Stefanović", 105000,
            DateTime.Today.AddDays(-3));

        kompanija = kompanija + new DevOpsInzenjer("Milica", "Milić", 98000,
            DateTime.Today.AddDays(-10));

        Console.WriteLine("ORIGINALNA LISTA");
        kompanija.PrikaziSvePodatke();

        kompanija.SortirajPoPlati();
        Console.WriteLine("\n\nLISTA SORTIRANA PO PLATI");
        kompanija.PrikaziSvePodatke();

        Console.WriteLine("\nZaposleni sa indeksom [0] (najniža plata):");
        Console.WriteLine(kompanija[0]);

        string putanja = "kompanija.bin";
        kompanija.UpisUFajl(putanja);

        Kompanija ucitanaKompanija = Kompanija.CitanjeIzFajla(putanja);

        Console.WriteLine("\n\nPODACI UČITANI IZ FAJLA");
        ucitanaKompanija.PrikaziSvePodatke();

        Console.WriteLine();
        try
        {
            ucitanaKompanija.PrikaziBonuse();
        }
        catch (PrevelikiBonus ex)
        {
            Console.WriteLine($"\n[IZUZETAK - PrevelikiBonus]: {ex.Message}");
        }

        Console.WriteLine("\n\nDemonstracija izuzetka PrevelikiBonus");
        Kompanija testKompanija = new Kompanija("Test firma");
        testKompanija = testKompanija + new WebDeveloper("Veliki", "Bonus", 300000,
            new List<string> { "C#", "Java", "Python", "Go", "Rust", "Kotlin" });

        try
        {
            testKompanija.PrikaziBonuse();
        }
        catch (PrevelikiBonus ex)
        {
            Console.WriteLine($"[IZUZETAK - PrevelikiBonus]: {ex.Message}");
        }

        Console.WriteLine("\nProgram završen. Pritisnite Enter za izlaz...");
        Console.ReadLine();
    }
}