using LabVezba1C_.Izuzeci;

namespace LabVezba1C_
{
    public class Kompanija
    {
        private string _naziv;
        private List<Zaposleni> _zaposleni;

        public const double maxBonus = 50000.0;

        public string Naziv
        {
            get => _naziv;
            set => _naziv = value;
        }

        public List<Zaposleni> Zaposleni
        {
            get => _zaposleni;
            set => _zaposleni = value;
        }

        public Zaposleni this[int indeks]
        {
            get => _zaposleni[indeks];
        }

        public Kompanija(string naziv)
        {
            _naziv = naziv;
            _zaposleni = new List<Zaposleni>();
        }

        public Kompanija(string naziv, List<Zaposleni> zaposleni)
        {
            _naziv = naziv;
            _zaposleni = zaposleni;
        }

        public static Kompanija operator +(Kompanija kompanija, Zaposleni zaposleni)
        {
            kompanija._zaposleni.Add(zaposleni);
            return kompanija;
        }

        public void SortirajPoPlati()
        {
            _zaposleni.Sort((a, b) => a.Plata.CompareTo(b.Plata));
        }

        public void PrikaziSvePodatke()
        {
            Console.WriteLine($"\nKompanija: {_naziv}");
            Console.WriteLine($"Ukupan broj zaposlenih: {_zaposleni.Count}\n");

            for (int i = 0; i < _zaposleni.Count; i++)
            {
                Console.WriteLine($"Zaposleni #{i + 1}");
                Console.WriteLine(_zaposleni[i]);
                _zaposleni[i].PrikaziSpecificneInformacije();
            }
        }

        public void PrikaziBonuse()
        {
            Console.WriteLine($"\nBonusi u kompaniji {_naziv}");
            foreach (var z in _zaposleni)
            {
                double bonus = z.ObraconajBonus();
                if (bonus > maxBonus)
                    throw new PrevelikiBonus(
                        $"Bonus za zaposlenog {z.Ime} {z.Prezime} iznosi {bonus:F2} RSD " +
                        $"što prelazi maksimalni bonus od {maxBonus:F2} RSD!");

                Console.WriteLine($"{z.Ime} {z.Prezime}: Bonus = {bonus:F2} RSD");
            }
        }

        public void UpisUFajl(string putanja)
        {
            BinaryWriter writer = null;
            try
            {
                writer = new BinaryWriter(File.Open(putanja, FileMode.Create));
                writer.Write(_naziv);
                writer.Write(_zaposleni.Count);
                foreach (var z in _zaposleni)
                    z.UpisUFajl(writer);
                Console.WriteLine($"\n[INFO] Kompanija uspešno upisana u fajl: {putanja}");
            }
            finally
            {
                if (writer != null)
                    writer.Close();
            }
        }

        public static Kompanija CitanjeIzFajla(string putanja)
        {
            BinaryReader reader = null;
            try
            {
                reader = new BinaryReader(File.Open(putanja, FileMode.Open));
                string naziv = reader.ReadString();
                int brojZaposlenih = reader.ReadInt32();
                var lista = new List<Zaposleni>();

                for (int i = 0; i < brojZaposlenih; i++)
                {
                    string tip = reader.ReadString();
                    switch (tip)
                    {
                        case "WebDeveloper":
                            lista.Add(WebDeveloper.CitanjeIzFajla(reader));
                            break;
                        case "QAInzenjer":
                            lista.Add(QAInzenjer.CitanjeIzFajla(reader));
                            break;
                        case "DevOpsInzenjer":
                            lista.Add(DevOpsInzenjer.CitanjeIzFajla(reader));
                            break;
                        default:
                            throw new Exception($"Nepoznat tip zaposlenog: {tip}");
                    }
                }

                Console.WriteLine($"[INFO] Kompanija uspešno pročitana iz fajla: {putanja}");
                return new Kompanija(naziv, lista);
            }
            finally
            {
                if (reader != null)
                    reader.Close();
            }
        }
    }
}
