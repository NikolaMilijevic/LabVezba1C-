namespace LabVezba1C_
{
    public class WebDeveloper : Zaposleni
    {
        private List<string> _tehnologije;

        public List<string> Tehnologije
        {
            get => _tehnologije;
            set => _tehnologije = value;
        }

        public WebDeveloper(string ime, string prezime, double plata, List<string> tehnologije)
            : base(ime, prezime, plata)
        {
            _tehnologije = tehnologije;
        }

        public override void PrikaziSpecificneInformacije()
        {
            Console.WriteLine($"[WebDeveloper] Poznate tehnologije ({_tehnologije.Count}): {string.Join(", ", _tehnologije)}");
        }

        public override double ObraconajBonus()
        {
            double procenat = _tehnologije.Count > 5 ? 0.20 : 0.10;
            return Plata * procenat;
        }

        public override void UpisUFajl(BinaryWriter writer)
        {
            writer.Write("WebDeveloper");
            writer.Write(Ime);
            writer.Write(Prezime);
            writer.Write(Plata);
            writer.Write(_tehnologije.Count);
            foreach (var t in _tehnologije)
                writer.Write(t);
        }

        public static WebDeveloper CitanjeIzFajla(BinaryReader reader)
        {
            string ime = reader.ReadString();
            string prezime = reader.ReadString();
            double plata = reader.ReadDouble();
            int broj = reader.ReadInt32();
            var tehnologije = new List<string>();
            for (int i = 0; i < broj; i++)
                tehnologije.Add(reader.ReadString());
            return new WebDeveloper(ime, prezime, plata, tehnologije);
        }
    }
}
