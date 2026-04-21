using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrediteBancare
{
    public delegate void SoldDepasitEventHandler(object sender, EventArgs e);
    [Serializable]
    abstract public class ContBancar
    {
        public event SoldDepasitEventHandler SoldDepasitEvent = null;

        private string IBAN_u;
        private string numarDeCard;
        private string sucursala;
        private double sold;

        public ContBancar()
        {
            this.IBAN_u = "Necunoscut";
            this.numarDeCard="Necunoscut";
            this.sucursala = "Necunoscuta";
            this.sold = 3000;
        }

        public ContBancar(string IBAN_u, string numarDeCard, string sucursala, double soldInitial)
        {
            this.IBAN_u = IBAN_u;
            this.numarDeCard=numarDeCard;
            this.sold = soldInitial;
            this.sucursala = sucursala;
        }

        public ContBancar(string IBAN_u, string numarDeCard, string sucursala)
        {
            this.IBAN_u = IBAN_u;
            this.numarDeCard = numarDeCard;
            this.sucursala = sucursala;
        }

        public string IBAN { get => IBAN_u; set => IBAN_u = value; }
        public string NumarDeCard { get => numarDeCard; set => numarDeCard = value; }

        public string Sucursala { get => sucursala; set => sucursala = value; }
        public double Sold
        {
            get { return sold; }
            set
            {
                sold = value;
                if (sold > 10000)
                    OnSoldDepasit(EventArgs.Empty);
            }
        }

        public void OnSoldDepasit(EventArgs e)
        {
            if (SoldDepasitEvent != null)
                SoldDepasitEvent(this, e);

        }
        public void Depune(double suma)
        {
            if (suma <= 0)
            {
                Console.WriteLine("Suma trebuie să fie mai mare decât 0 pentru a fi depusă în cont.");
            }
            else
            {
                sold += suma;
                Console.WriteLine("Suma de " + suma + " lei a fost depusă cu succes în contul " + IBAN_u + ".");
            }
        }

        public void Retrage(double suma)
        {
            if (suma <= 0)
            {
                Console.WriteLine("Suma trebuie să fie mai mare decât 0 pentru a fi retrasă din cont.");
            }
            else if (suma > sold)
            {
                Console.WriteLine("Nu există suficienți bani în cont pentru a retrage suma specificată.");
            }
            else
            {
                sold -= suma;
                Console.WriteLine("Suma de " + suma + " lei a fost retrasă cu succes din contul " + IBAN_u + ".");
            }
        }

        public override string ToString()
        {
            return "Contul " + IBAN_u + ",nr.de card:" + numarDeCard + " la " + sucursala;
        }
       
        public abstract double spuneSold();
    }
}
