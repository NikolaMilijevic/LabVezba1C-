namespace LabVezba1C_
{
    public class QAInzenjer : Zaposleni
    {
        private int _brojtestovaDnevno;

        public int BrojTestovaDnevno
        {
            get => _brojtestovaDnevno;
            set => _brojtestovaDnevno = value;
        }

        public QAInzenjer(string ime, string prezime, double plata, int brojTestovaDnevno)
            : base(ime, prezime, plata)
        {
            _brojtestovaDnevno = brojTestovaDnevno;
        }

        public override void PrikaziSpecificneInformacije()
        {
            Console.WriteLine($"[QA Inženjer] Broj testova na dnevnom nivou: {_brojtestovaDnevno}");
        }

        public override double ObraconajBonus()
        {
            double procenat = _brojtestovaDnevno > 10 ? 0.10 : 0.05;
            return Plata * procenat;
        }

        public override void UpisUFajl(BinaryWriter writer)
        {
            writer.Write("QAInzenjer");
            writer.Write(Ime);
            writer.Write(Prezime);
            writer.Write(Plata);
            writer.Write(_brojtestovaDnevno);
        }

        public static QAInzenjer CitanjeIzFajla(BinaryReader reader)
        {
            string ime = reader.ReadString();
            string prezime = reader.ReadString();
            double plata = reader.ReadDouble();
            int brojTestova = reader.ReadInt32();
            return new QAInzenjer(ime, prezime, plata, brojTestova);
        }
    }
}
