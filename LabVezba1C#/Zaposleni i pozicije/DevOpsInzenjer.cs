namespace LabVezba1C_
{
    public class DevOpsInzenjer : Zaposleni
    {
        private DateTime _datumPregleda;

        public DateTime DatumPregleda
        {
            get => _datumPregleda;
            set => _datumPregleda = value;
        }

        public DevOpsInzenjer(string ime, string prezime, double plata, DateTime datumPregleda)
            : base(ime, prezime, plata)
        {
            _datumPregleda = datumPregleda;
        }

        public override void PrikaziSpecificneInformacije()
        {
            Console.WriteLine($"[DevOps Inženjer] Poslednji pregled računara: {_datumPregleda:dd.MM.yyyy}");
        }

        public override double ObraconajBonus()
        {
            double procenat = (DateTime.Today - _datumPregleda).TotalDays <= 7 ? 0.30 : 0.15;
            return Plata * procenat;
        }

        public override void UpisUFajl(BinaryWriter writer)
        {
            writer.Write("DevOpsInzenjer");
            writer.Write(Ime);
            writer.Write(Prezime);
            writer.Write(Plata);
            writer.Write(_datumPregleda.ToBinary());
        }

        public static DevOpsInzenjer CitanjeIzFajla(BinaryReader reader)
        {
            string ime = reader.ReadString();
            string prezime = reader.ReadString();
            double plata = reader.ReadDouble();
            DateTime datum = DateTime.FromBinary(reader.ReadInt64());
            return new DevOpsInzenjer(ime, prezime, plata, datum);
        }
    }
}
