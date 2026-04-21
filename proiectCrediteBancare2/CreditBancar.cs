using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrediteBancare
{
    [Serializable]
    public class CreditBancar : ContBancar, IServiciuBancar, ICloneable, IComparable
    {
        private double sumaImprumutata;
        private double rataDobanda;
        private int durataLuni;
        private string tipCredit;

    
        public CreditBancar():base()
        {
            this.sumaImprumutata = 0.0;
            this.rataDobanda = 0.0;
            this.durataLuni = 0;
            this.tipCredit = "Necunoscut";
        }

        public CreditBancar(string IBAN,string numarDeCard, string sucursala, double sold, double sumaImprumutata, double rataDobanda, int durataLuni, string tipCredit)
        : base(IBAN,numarDeCard, sucursala, sold)
        {
            this.sumaImprumutata = sumaImprumutata;
            this.rataDobanda = rataDobanda;
            this.durataLuni = durataLuni;
            this.tipCredit = tipCredit;
        }

        public CreditBancar(string IBAN, string numarDeCard, string sucursala, double sumaImprumutata, double rataDobanda, int durataLuni, string tipCredit)
        : base(IBAN, numarDeCard, sucursala)
        {
            this.sumaImprumutata = sumaImprumutata;
            this.rataDobanda = rataDobanda;
            this.durataLuni = durataLuni;
            this.tipCredit = tipCredit;
        }

        public double SumaImprumutata { get => sumaImprumutata; set => sumaImprumutata = value; }
        public double RataDobanda { get => rataDobanda; set => rataDobanda = value; }
        public int DurataLuni { get => durataLuni; set => durataLuni = value; }
        public string TipCredit { get => tipCredit; set => tipCredit = value; }

        public object Clone()
        {
            CreditBancar clona = (CreditBancar)this.MemberwiseClone();
            return clona;
        }

        public double CalculeazaRataLunara()
        {

            double rataLunara;
            double dobandaLunara = rataDobanda / 1200;
            if (rataDobanda == 0)
            {
                rataLunara = sumaImprumutata / durataLuni;
            }
            else
            {
                double multiplicator = Math.Pow(1 + dobandaLunara, durataLuni);
                rataLunara = sumaImprumutata * dobandaLunara * multiplicator / (multiplicator - 1);
            }
            return rataLunara;

        }

        public int CompareTo(object obj)
        {
            CreditBancar c = (CreditBancar)obj;
            if (this.CalculeazaRataLunara() < c.CalculeazaRataLunara())
                return -1;
            else
            if (this.CalculeazaRataLunara() < c.CalculeazaRataLunara())
                return 1;
            else
                return 0;
        }

        public override double spuneSold()
        {
            return Sold;
        }

        public override string ToString()
        {
            string rezultat = base.ToString() + ",tip de credit:" + tipCredit + ",imprumutat:" + sumaImprumutata + ",dobanda anuala:" + rataDobanda + ",durata:" + durataLuni + " luni.Rata lunara:"+Math.Round(CalculeazaRataLunara(),2);
            return rezultat;
        }

        public static explicit operator double(CreditBancar c)
        {
            return c.CalculeazaRataLunara();
        }
    }
}
