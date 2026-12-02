using System;
using System.Collections.Generic;

namespace KontoBankoweApp
{
    public class HistoriaOperacji
    {
        public List<string> operacje = new List<string>();
        public void Dodaj(string opis) => operacje.Add(opis);
        public void Pokaz()
        {
            foreach (var op in operacje) Console.WriteLine(" - " + op);
        }
    }

    public class KontoBankowe
    {
        private string numerKonta;
        private string wlasciciel;
        private decimal saldo;
        protected HistoriaOperacji historia = new HistoriaOperacji();

        public KontoBankowe(string numer, string wlasciciel, decimal saldo)
        {
            this.numerKonta = numer;
            this.wlasciciel = wlasciciel;
            this.saldo = saldo >= 0 ? saldo : 0;
        }

        public string PobierzNumerKonta() => numerKonta;
        public decimal PobierzSaldo() => saldo;
        protected void ZmienSaldo(decimal kwota) { if (saldo + kwota >= 0) saldo += kwota; }

        public virtual string PokazTyp() => "Konto zwykłe";
        public virtual void PokazDane() => Console.WriteLine($"{PokazTyp()} | Nr: {numerKonta} | Właściciel: {wlasciciel} | Saldo: {saldo} zł");

        public void Wplac(decimal kwota)
        {
            if (kwota <= 0) { Console.WriteLine("Błędna kwota"); return; }
            saldo += kwota;
            historia.Dodaj($"Wpłata: +{kwota} zł");
        }

        public void Wyplac(decimal kwota)
        {
            if (kwota <= 0 || kwota > saldo) { Console.WriteLine("Brak środków lub zła kwota"); return; }
            saldo -= kwota;
            historia.Dodaj($"Wypłata: -{kwota} zł");
        }

        public void Przelew(KontoBankowe odbiorca, decimal kwota)
        {
            if (odbiorca == null || odbiorca == this || kwota <= 0 || kwota > saldo)
            {
                Console.WriteLine("Przelew odrzucony");
                return;
            }
            saldo -= kwota;
            odbiorca.saldo += kwota;
            historia.Dodaj($"Przelew do {odbiorca.numerKonta}: -{kwota} zł");
            odbiorca.historia.Dodaj($"Przelew od {numerKonta}: +{kwota} zł");
        }

        public void PokazHistorie()
        {
            Console.WriteLine($"Historia ({numerKonta}):");
            historia.Pokaz();
        }
    }

    public class KontoOszczednosciowe : KontoBankowe
    {
        private decimal oprocentowanie;

        public KontoOszczednosciowe(string numer, string wlasciciel, decimal saldo, decimal oprocentowanie)
            : base(numer, wlasciciel, saldo)
        {
            this.oprocentowanie = oprocentowanie >= 0 ? oprocentowanie : 0;
        }

        public void NaliczOdsetki()
        {
            decimal odsetki = PobierzSaldo() * oprocentowanie / 100;
            if (odsetki > 0)
            {
                ZmienSaldo(odsetki);
                historia.Dodaj($"Odsetki: +{odsetki} zł");
            }
        }

        public override string PokazTyp() => "Konto oszczędnościowe";
        public override void PokazDane()
        {
            base.PokazDane();
            Console.WriteLine($"   Oprocentowanie: {oprocentowanie}%");
        }
    }

    public class KontoFirmowe : KontoBankowe
    {
        private string nazwaFirmy;
        private string nip;

        public KontoFirmowe(string numer, string wlasciciel, decimal saldo, string firma, string nip)
            : base(numer, wlasciciel, saldo)
        {
            this.nazwaFirmy = firma;
            this.nip = nip;
        }

        public void PokazDaneFirmy() => Console.WriteLine($"   Firma: {nazwaFirmy}, NIP: {nip}");

        public void PobierzOplate(decimal kwota)
        {
            if (kwota > 0 && PobierzSaldo() >= kwota)
            {
                ZmienSaldo(-kwota);
                historia.Dodaj($"Opłata: -{kwota} zł");
            }
            else Console.WriteLine("Brak środków na opłatę");
        }

        public override string PokazTyp() => "Konto firmowe";
        public override void PokazDane()
        {
            base.PokazDane();
            PokazDaneFirmy();
        }
    }

    class Program
    {
        static void Main()
        {
            var k1 = new KontoBankowe("101", "Jan", 1000);
            var k2 = new KontoBankowe("102", "Anna", 500);
            var k3 = new KontoOszczednosciowe("201", "Piotr", 2000, 5);
            var k4 = new KontoFirmowe("301", "Marek", 3000, "TechPol", "1234567890");
            var k5 = new KontoFirmowe("302", "Ewa", 800, "EwaDesign", "9876543210");

            KontoBankowe[] konta = { k1, k2, k3, k4, k5 };
            foreach (var k in konta) k.PokazDane();

            k1.Wplac(200);
            k2.Wplac(100);
            k3.Wplac(500);

            k1.Wyplac(150);
            k5.Wyplac(200);

            k1.Przelew(k2, 300);
            k4.Przelew(k3, 400);
            k1.Przelew(k1, 50);

            k3.NaliczOdsetki();
            k4.PobierzOplate(100);

            Console.WriteLine("\nPo operacjach:");
            foreach (var k in konta) k.PokazDane();

            Console.WriteLine();
            k1.PokazHistorie();
            k3.PokazHistorie();
            k4.PokazHistorie();
        }
    }
}