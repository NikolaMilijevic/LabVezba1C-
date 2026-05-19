namespace LabVezba1C_
{
    public abstract class Zaposleni
    {
        private string _ime;
        private string _prezime;
        private double _plata;

        public string Ime
        {
            get => _ime;
            set => _ime = value;
        }

        public string Prezime
        {
            get => _prezime;
            set => _prezime = value;
        }

        public double Plata
        {
            get => _plata;
            set => _plata = value;
        }

        public Zaposleni(string ime, string prezime, double plata)
        {
            _ime = ime;
            _prezime = prezime;
            _plata = plata;
        }

        public abstract void PrikaziSpecificneInformacije();

        public abstract double ObraconajBonus();

        public abstract void UpisUFajl(BinaryWriter writer);

        public override string ToString()
        {
            return $"Ime: {_ime}, Prezime: {_prezime}, Plata: {_plata:F2} RSD";
        }
    }
}
