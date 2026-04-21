using CrediteBancare;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics.Eventing.Reader;
using proiectCrediteBancare2;

namespace CrediteBancare
{
    public partial class Form1 : Form
    {
        List<Client> listaClienti = new List<Client>();
        List<CreditBancar> listaCredite = new List<CreditBancar>();
        public Form1()
        {
            InitializeComponent();
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            if (tbIBAN.Text == "")
                errorProvider1.SetError(tbIBAN, "Introduceti IBAN-ul!");
            else
               if (tbNumarDeCard.Text == "")
                errorProvider1.SetError(tbNumarDeCard, "Introduceti numarul cardului!");
            else
               if (tbSucursala.Text == "")
                errorProvider1.SetError(tbSucursala, "Introduceti Sucursala!");
            else
               if (tbSold.Text == "")
                errorProvider1.SetError(tbSold, "Introduceti soldul inițial!");
            else
               if (tbSumaImprumutata.Text == "")
                errorProvider1.SetError(tbSumaImprumutata, "Introduceti suma imprumutata!");
            else
               if (tbRataDobanda.Text == "")
                errorProvider1.SetError(tbRataDobanda, "Introduceti rata dobanzii!");
            else
               if (tbDurataLuni.Text == "")
                errorProvider1.SetError(tbDurataLuni, "Introduceti numarul de luni!");
            else
            if (cbTipCredit.Text == "")
                errorProvider1.SetError(cbTipCredit, "Selectati tipul de credit dorit!");
            else
            if (tbNume.Text == "")
                errorProvider1.SetError(tbNume, "Introduceti numele!");
            else
               if (tbCNP.Text == "")
                errorProvider1.SetError(tbCNP, "Introduceti CNP-ul!");
            else
               if (tbTelefon.Text == "")
                errorProvider1.SetError(tbTelefon, "Introduceti nr de telefon!");
            else
               if (tbAdresa.Text == "")
                errorProvider1.SetError(tbAdresa, "Introduceti Adresa!");
            else
               if (tbEmail.Text == "")
                errorProvider1.SetError(tbEmail, "Introduceti Email-ul!");
            else
               if (tbDataNastere.Text == "")
                errorProvider1.SetError(tbDataNastere, "Introduceti data nasterii!");
            else
            if (tbCNP.Text.Substring(1, 2) !=tbDataNastere.Text.Substring(8,2) )
            {
                errorProvider1.SetError(tbDataNastere, "Anul nasterii nu corespunde cu anul din CNP!");
                errorProvider1.SetError(tbCNP, "Anul nasterii din CNP nu corespunde cu anul nasterii!");
            }
            else 
            if (tbCNP.Text.Substring(3, 2) != tbDataNastere.Text.Substring(3, 2))
            {
                errorProvider1.SetError(tbDataNastere, "Luna nasterii nu corespunde cu luna din CNP!");
                errorProvider1.SetError(tbCNP, "Luna nasterii din CNP nu corespunde cu luna nasterii!");
            }
            else
            if (tbCNP.Text.Substring(5, 2) != tbDataNastere.Text.Substring(0, 2))
            {
                errorProvider1.SetError(tbDataNastere, "Ziua nasterii nu corespunde cu ziua din CNP!");
                errorProvider1.SetError(tbCNP, "Ziua nasterii din CNP nu corespunde cu ziua nasterii!");
            }
            else
            {
                errorProvider1.Clear();
                try
                {
                    string IBAN = tbIBAN.Text;
                    string numarDeCard = tbNumarDeCard.Text;
                    string Sucursala = tbSucursala.Text;
                    string Sold = tbSold.Text;
                    double SoldD = Convert.ToDouble(Sold);
                    string sumaImprumutata = tbSumaImprumutata.Text;
                    double sumaImprumutataD = Convert.ToDouble(sumaImprumutata);
                    string rataDobanda = tbRataDobanda.Text;
                    double rataDobandaD = Convert.ToDouble(rataDobanda);
                    string durataLuni = tbDurataLuni.Text;
                    int durataLuniI = Convert.ToInt32(durataLuni);
                    string tipCredit = cbTipCredit.Text;

                    CreditBancar credit = new CreditBancar(IBAN,numarDeCard, Sucursala, SoldD, sumaImprumutataD, rataDobandaD, durataLuniI,tipCredit);
                    MessageBox.Show(credit.ToString());
                    listaCredite.Add(credit);

                    //double rataLunara = credit.CalculeazaRataLunara();
                    //tbRataLunara.Text = String.Format("{0:f2}", rataLunara);

                    string nume = tbNume.Text;
                    string CNP = tbCNP.Text;
                    string telefon = tbTelefon.Text;
                    string adresa = tbAdresa.Text;
                    string email = tbEmail.Text;

                    string dataNastereS = tbDataNastere.Text;
                    string[] vectdataNastereS = dataNastereS.Split('.');
                    int[] vectdataNastere = new int[vectdataNastereS.Length];
                    for (int i = 0; i < vectdataNastereS.Length; i++)
                        vectdataNastere[i] = Convert.ToInt32(vectdataNastereS[i]);

                    Client client = new Client(nume, CNP, telefon, adresa, email, vectdataNastere);
                    client.Credit = credit;

                    MessageBox.Show(client.ToString());
                    listaClienti.Add(client);

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    tbIBAN.Clear();
                    tbNumarDeCard.Clear();
                    tbSucursala.Clear();
                    tbSold.Clear();
                    tbSumaImprumutata.Clear();
                    tbRataDobanda.Clear();
                    tbDurataLuni.Clear();
                    cbTipCredit.Text="";

                    tbNume.Clear();
                    tbCNP.Clear();
                    tbTelefon.Clear();
                    tbAdresa.Clear();
                    tbEmail.Clear();
                    tbDataNastere.Clear();
                    tbRataLunara.Clear();
                }
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Form2 frm = new Form2(listaClienti);
           
            frm.ShowDialog();
        }
        
        private void salvareFisierTextToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StreamWriter sw = new StreamWriter("fisier.txt");
            sw.WriteLine(tbIBAN.Text);
            sw.WriteLine(tbNumarDeCard.Text);
            sw.WriteLine(tbSucursala.Text);
            sw.WriteLine(tbSold.Text);
            sw.WriteLine(tbSumaImprumutata.Text);
            sw.WriteLine(tbRataDobanda.Text);
            sw.WriteLine(tbDurataLuni.Text);
            sw.WriteLine(cbTipCredit.Text);

            sw.WriteLine(tbNume.Text);
            sw.WriteLine(tbCNP.Text);
            sw.WriteLine(tbTelefon.Text);
            sw.WriteLine(tbAdresa.Text);
            sw.WriteLine(tbEmail.Text);
            sw.WriteLine(tbDataNastere.Text);

            sw.Close();
        }

        private void restaurareDateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StreamReader sr = new StreamReader("fisier.txt");
                tbIBAN.Text = sr.ReadLine();
                tbNumarDeCard.Text = sr.ReadLine();
                tbSucursala.Text = sr.ReadLine();
                tbSold.Text = sr.ReadLine();
                tbSumaImprumutata.Text = sr.ReadLine();
                tbRataDobanda.Text = sr.ReadLine();
                tbDurataLuni.Text = sr.ReadLine();
                cbTipCredit.Text = sr.ReadLine();

                tbNume.Text = sr.ReadLine();
                tbCNP.Text = sr.ReadLine();
                tbTelefon.Text = sr.ReadLine();
                tbAdresa.Text = sr.ReadLine();
                tbEmail.Text = sr.ReadLine();
                tbDataNastere.Text = sr.ReadLine();
                sr.Close();
        }
        private void tbIBAN_Validating(object sender, CancelEventArgs e)
        {
            if (tbIBAN.Text.Length != 24)
            {
                MessageBox.Show("IBAN-ul trebuie sa aiba 24 de caractere!");
            }
        }
       
        private void tbNumarDeCard_Validating(object sender, CancelEventArgs e)
        {
            if(tbNumarDeCard.Text.Length!=16)
            {
                MessageBox.Show("Numarul cardului trebuie sa contina 16 caractere!");

            }
        }

        private void tbSold_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar == '.' || e.KeyChar == (char)8)
                e.Handled = false;
            else
                e.Handled = true;
        }

        private void tbIBAN_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (tbIBAN.Text.Length >= 24)
                e.Handled = true;
        }
        private void tbNumarDeCard_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar == '.' || e.KeyChar == (char)8)
                e.Handled = false;
            else
                e.Handled = true;
        }

        private void tbSumaImprumutata_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar == '.' || e.KeyChar == (char)8)
                e.Handled = false;
            else
                e.Handled = true;
        }

        private void tbDurataLuni_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar == (char)8)
                e.Handled = false;
            else
                e.Handled = true;
        }
        private void tbCNP_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar == (char)8)
                    e.Handled = false;
                else 
                    e.Handled = true;

            if (tbCNP.Text.Length >= 13)
                e.Handled = true;
        }
        private void tbCNP_Validating(object sender, CancelEventArgs e)
        {
            if (tbCNP.Text.Length != 13)
            {
                MessageBox.Show("CNP-ul trebuie sa contina exact 13 cifre!");
                e.Cancel = true;
            }
            else
                e.Cancel = false;
        }

        private void tbTelefon_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar == (char)8)
                    e.Handled = false;
                else 
                    e.Handled = true;
            if (tbTelefon.Text.Length >= 10)
                e.Handled = true;
        }

        private void tbTelefon_Validating(object sender, CancelEventArgs e)
        {
            if (tbTelefon.Text.Length != 10)
            {
                MessageBox.Show("Numarul de telefon trebuie sa contina exact 10 cifre!");
                e.Cancel = true;
            }
            else
                e.Cancel = false;
        }

        private void tbRataDobanda_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar == '.' || e.KeyChar == (char)8)
                e.Handled = false;
            else
                e.Handled = true;
        }
        public double CalculeazaRataLunara(double sumaImprumutata, double rataDobanda, int numarPlati)
        {
            double rataLunara;

            double dobandaLunara = rataDobanda / 1200;

            if (rataDobanda == 0)
            {
                rataLunara = sumaImprumutata / numarPlati;
            }
            else
            {
                double multiplicator = Math.Pow(1 + dobandaLunara, numarPlati);

                rataLunara = sumaImprumutata * dobandaLunara * multiplicator / (multiplicator - 1);
            }

            return rataLunara;
        }
        private void button3_Click(object sender, EventArgs e)
        {

            double plataFinala, soldImprumut, rataDobanda, sumaImprumutata, rataLunara;
            int durataLuni;

            double.TryParse(tbSumaImprumutata.Text, out sumaImprumutata);
            double.TryParse(tbRataDobanda.Text, out rataDobanda);
            double.TryParse(tbRataLunara.Text, out rataLunara);
            int.TryParse(tbDurataLuni.Text, out durataLuni);
            rataLunara = CalculeazaRataLunara(sumaImprumutata, rataDobanda, durataLuni);
            tbRataLunara.Text = String.Format("{0:f2}", rataLunara);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            tbSumaImprumutata.Text = "";
            tbDurataLuni.Text = "";
            tbRataDobanda.Text = "";
            tbRataLunara.Text = "";
            button3.Enabled = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();

        
            form3.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();

            form4.Show();

        }

        private void button7_Click(object sender, EventArgs e)
        {
            StreamWriter sw = new StreamWriter("card.txt");
            sw.WriteLine(tbSucursala.Text);
            sw.WriteLine(tbNumarDeCard.Text);
            sw.WriteLine(tbNume.Text);
           
            sw.Close();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
        }

        private void salvareFisierCePermiteCaraterSeparatorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (StreamWriter sw = new StreamWriter("fisier2.txt", true))
            {
                sw.WriteLine();
                sw.Write(tbNume.Text + ";");
                sw.Write(tbCNP.Text + ";");
                sw.Write(tbIBAN.Text + ";");
                sw.Write(tbNumarDeCard.Text + ";");
                sw.Write(tbSucursala.Text + ";");
                sw.Write(tbSumaImprumutata.Text + ";");
                sw.Write(tbRataDobanda.Text + ";");
                sw.Write(tbDurataLuni.Text + ";");
                sw.Write(cbTipCredit.Text + ";");
            }
        }

      
    }
}
