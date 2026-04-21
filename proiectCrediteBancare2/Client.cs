using CrediteBancare;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace CrediteBancare
{
    [Serializable]
    public class Client : ICloneable, IComparable
    {
        private string nume;
        private string CNP_u;
        private string telefon;
        private string adresa;
        private string email;
        private int[] dataNasterii;
        private CreditBancar credit;

        public Client()
        {
            this.nume = "Anonim";
            this.CNP_u = "Necunoscut";
            this.telefon = "076xxxxxx";
            this.adresa = "Necunoscuta";
            this.email = "Necunoscut";
            this.dataNasterii = new int[] { 31, 12, 2006 };
        }
        public Client(string nume, string CNP, string telefon, string adresa, string email, int[] data)
        {
            this.nume = nume;
            this.CNP_u = CNP;
            this.telefon = telefon;
            this.adresa = adresa;
            this.email = email;
            this.dataNasterii = data;
        }
        
        public Client(string nume,string CNP)
        {
            this.nume = nume;
            this.CNP_u = CNP;
        }

        public string Nume { get => nume; set => nume = value; }
        public string CNP { get => CNP_u; set => CNP_u = value; }
        public string Telefon { get => telefon; set => telefon = value; }
        public string Adresa { get => adresa; set => adresa = value; }
        public string Email { get => email; set => email = value; }
        public int[] DataNasterii { get => dataNasterii; set => dataNasterii = value; }
        public CreditBancar Credit { get => credit; set => credit = value; }

        public object Clone()
        {
            Client clona = (Client)this.MemberwiseClone();
            CreditBancar creditNou = (CreditBancar)credit.Clone();
            clona.credit = creditNou;
            return clona;
        }

        public override string ToString()
        {
            string rezultat= "Clientul cu numele " + nume + " si CNP-ul "
                    + CNP + " are numarul de telefon " + telefon +
                    ".Are domiciul la adresa " + adresa + " , email-ul "
                    + email; 
            if(dataNasterii!=null)
            {
                rezultat= rezultat + " si are data nasterii:";
                int i;
                for( i=0;i<3;i++)
                {
                    rezultat += dataNasterii[i] + ".";
                }
                if (i < dataNasterii.Length)
                    rezultat += " Informatii suplimentare:";
                while (i< dataNasterii.Length)
                {
                    rezultat += dataNasterii[i] + " ";
                    i++;
                }
            }
            return rezultat;
        }

        public int CalculVarsta(int[] dataNasterii)
        {
            DateTime dataNasteriiDateTime = new DateTime(dataNasterii[2], dataNasterii[1], dataNasterii[0]);
            int varsta = DateTime.Today.Year - dataNasteriiDateTime.Year;
            if (dataNasteriiDateTime.Date > DateTime.Today.AddYears(-varsta)) varsta--;

            return varsta;
        }

        public void acordaCredit(Client client)
        {
            int varstaClient = CalculVarsta(client.DataNasterii);
            if (varstaClient >= 18 && varstaClient <= 65)
            {
                Console.WriteLine("Crediul a fost acordat cu succes pentru clientul " + client.Nume);
            }
            else
            {
                Console.WriteLine("Clientul nu indeplineste criteriile de acordare ale creditului.");
            }
        }
        public int CompareTo(object obj)
        {
            Client c = (Client)obj;
            if (this.CalculVarsta(this.dataNasterii) < c.CalculVarsta(c.dataNasterii))
                return -1;
            else
               if (this.CalculVarsta(this.dataNasterii) > c.CalculVarsta(c.dataNasterii))
                return 1;
            else
                return string.Compare(this.nume, c.nume);
        }

        public int this[int index]
        {
            get
            {
                if (dataNasterii != null && index >= 0 && index <= 2)
                {
                    return dataNasterii[index];
                }
                else
                    return 0;
            }
            set
            {
                if (dataNasterii != null && index >= 0 && index <= 2 && ((value >= 1 && value <= 30) || (value >= 1 && value <= 12) || (value >= 1950 && value <= 2024)))
                {
                    dataNasterii[index] = value;

                }
            }
        }
        //se poate adauga nota primita la nastere,ora la care s-a nascut,etc
        public static Client operator +(Client c, int val)
        {
            int[] data = new int[c.DataNasterii.Length + 1];
            for (int i = 0; i < c.DataNasterii.Length; i++)
                data[i] = c.DataNasterii[i];
            data[data.Length - 1] = val;
            c.DataNasterii = data;
            return c;
        }

        public static Client operator +(int val, Client c)
        {
            return c + val;
        }
    }

}
