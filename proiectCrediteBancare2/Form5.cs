using CrediteBancare;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proiectCrediteBancare2
{
    public partial class Form5 : Form
    {
        int y = 10;
        List<Client> listaClienti = new List<Client>();
        List<CreditBancar> listaCredite = new List<CreditBancar>();

        public Form5()
        {
            InitializeComponent();
            incarcaDate();
            listView1.Columns.Add("Rata lunara");
        }
        public void incarcaDate()
        {
            StreamReader sr = new StreamReader("fisier2.txt");
            string linie = null;
            while ((linie = sr.ReadLine()) != null)
            {
                string nume = linie.Split(';')[0];
                string CNP = linie.Split(';')[1];
                string IBAN = linie.Split(';')[2];
                string numarCard = linie.Split(';')[3];
                string sucursala = linie.Split(';')[4];
                double sumaImprumutata = Convert.ToDouble(linie.Split(';')[5]);
                double rataDobanda = Convert.ToDouble(linie.Split(';')[6]);
                int durataLuni = Convert.ToInt32(linie.Split(';')[7]);
                string tipCredit = linie.Split(';')[8];

                CreditBancar creditBancar = new CreditBancar(IBAN, numarCard, sucursala, sumaImprumutata, rataDobanda, durataLuni, tipCredit);
                listaCredite.Add(creditBancar);

                Client client = new Client(nume, CNP);
                client.Credit = creditBancar;
                listaClienti.Add(client);
            }
            sr.Close();
            MessageBox.Show("Date incarcate!");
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

        private void button1_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            foreach (Client c in listaClienti)
            {
                ListViewItem itm = new ListViewItem(c.Nume);
                itm.SubItems.Add(c.CNP);
                itm.SubItems.Add(c.Credit.IBAN);
                itm.SubItems.Add(c.Credit.NumarDeCard);
                itm.SubItems.Add(c.Credit.Sucursala);
                itm.SubItems.Add(c.Credit.SumaImprumutata.ToString());
                itm.SubItems.Add(c.Credit.RataDobanda.ToString());
                itm.SubItems.Add(c.Credit.DurataLuni.ToString());
                itm.SubItems.Add(c.Credit.TipCredit.ToString());
                double rataLunara = CalculeazaRataLunara(c.Credit.SumaImprumutata, c.Credit.RataDobanda, c.Credit.DurataLuni);
                string rataLunara2 = String.Format("{0:f2}", rataLunara);
                itm.SubItems.Add(rataLunara2);

                listView1.Items.Add(itm);
            }
        }

        private void pd_print(object sender, PrintPageEventArgs e)
        {
            Graphics gr = e.Graphics;
            Rectangle rec = e.PageBounds;
            Font fond = new Font("Arial", 10);
            Brush br = new SolidBrush(Color.Black);
            float yPos = rec.Top + 20;

            for (int i = 0; i < listView1.Columns.Count; i++)
            {
                gr.DrawString(listView1.Columns[i].Text, listView1.Font, br, new PointF(2 * i * 42, yPos));
            }

            yPos += 20;
            foreach (ListViewItem itm in listView1.Items)
            {
                for (int i = 0; i < itm.SubItems.Count; i++)
                {
                    string text = itm.SubItems[i].Text;
                    //valorile corespunzatoare CNP-ului,codului IBAN si numarului de card au fost trunchiate deoarece sunt date confidentiale
                    if (text.Length > 10 && (i == 1 || i == 2 || i == 3))
                        text = text.Substring(0, 10);

                    gr.DrawString(text, listView1.Font, br, new PointF(2 * i * 42, yPos));
                }
                yPos += 20;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += new PrintPageEventHandler(pd_print);
            PrintPreviewDialog dlg = new PrintPreviewDialog();
            dlg.Document = pd;
            dlg.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listView2.Items.Clear();
            foreach (Client c in listaClienti)
            {
                ListViewItem itm = new ListViewItem(c.Nume);
                itm.SubItems.Add(c.CNP);
                listView2.Items.Add(itm);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            foreach (CreditBancar c in listaCredite)
            {
                listBox1.Items.Add(c.ToString());
            }
        }

        private void textBox1_MouseDown(object sender, MouseEventArgs e)
        {
            textBox1.DoDragDrop(textBox1.Text, DragDropEffects.Copy | DragDropEffects.Move);
        }

        private void panel1_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.None;
            if (((e.KeyState & 8) == 8) && (e.AllowedEffect & DragDropEffects.Copy) == DragDropEffects.Copy)
                e.Effect = DragDropEffects.Copy;
            else
            if ((e.AllowedEffect & DragDropEffects.Move) == DragDropEffects.Move)
                e.Effect = DragDropEffects.Move;
        }

        private void panel1_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(ListView.SelectedListViewItemCollection)))
            {
                ListView.SelectedListViewItemCollection listViewItems = (ListView.SelectedListViewItemCollection)e.Data.GetData(typeof(ListView.SelectedListViewItemCollection));

                Graphics gr = panel1.CreateGraphics();
                foreach (ListViewItem item in listViewItems)
                {
                    string text = item.Text;
                    gr.DrawString(text, this.Font, new SolidBrush(Color.DarkTurquoise), 10, y);
                    y += 20;
                }

                if (e.Effect == DragDropEffects.Move)
                {
                    foreach (ListViewItem selectedItem in listViewItems)
                    {
                        listView2.Items.Remove(selectedItem);
                    }
                }
            }
            else if (e.Data.GetDataPresent(typeof(string)))
            {
                string text = e.Data.GetData(typeof(string)).ToString();
                Graphics gr = panel1.CreateGraphics();
                gr.DrawString(text, this.Font, new SolidBrush(Color.Black), 10, y);
                y += 20;

                if (e.Effect == DragDropEffects.Move)
                {
                    textBox1.Clear();
                    listBox1.Items.Remove(listBox1.SelectedItem);
                }
            }

            if (y > panel1.Height)
            {
                MessageBox.Show("Cosul e plin!");
                panel1.Invalidate();
                y = 10;
            }
        }

        private void listBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (listBox1.Items.Count > 0)
                listBox1.DoDragDrop(listBox1.SelectedItem, DragDropEffects.Copy | DragDropEffects.Move);
        }

        private void listBox1_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.None;
            if (((e.KeyState & 8) == 8) && (e.AllowedEffect & DragDropEffects.Copy) == DragDropEffects.Copy)
                e.Effect = DragDropEffects.Copy;
            else
            if ((e.AllowedEffect & DragDropEffects.Move) == DragDropEffects.Move)
                e.Effect = DragDropEffects.Move;
        }

        private void listBox1_DragDrop(object sender, DragEventArgs e)
        {
            string text = e.Data.GetData(typeof(string)).ToString();
            foreach (CreditBancar c in listaCredite)
                if (c.IBAN == text)
                    listBox1.Items.Add(c.ToString());
            if (e.Effect == DragDropEffects.Move)
                textBox1.Clear();
        }

        private void listView2_MouseDown(object sender, MouseEventArgs e)
        {
            if (listView2.Items.Count > 0)
                listView2.DoDragDrop(listView2.SelectedItems, DragDropEffects.Copy | DragDropEffects.Move);
        }

        private void listView2_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.None;
            if (((e.KeyState & 8) == 8) && (e.AllowedEffect & DragDropEffects.Copy) == DragDropEffects.Copy)
                e.Effect = DragDropEffects.Copy;
            else
            if ((e.AllowedEffect & DragDropEffects.Move) == DragDropEffects.Move)
                e.Effect = DragDropEffects.Move;
        }

        private void listView2_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(ListView.SelectedListViewItemCollection)))
            {
                ListView.SelectedListViewItemCollection items = (ListView.SelectedListViewItemCollection)e.Data.GetData(typeof(ListView.SelectedListViewItemCollection));
                foreach (ListViewItem item in items)
                {

                    listView2.Items.Add((ListViewItem)item.Clone());
                }
            }
        }
       

        private void button5_Click(object sender, EventArgs e)
        {
            StringBuilder dataBuilder = new StringBuilder();
            foreach (Client c in listaClienti)
            {
                dataBuilder.AppendLine("Nume "+c.Nume+" CNP "+c.CNP);
            }

            Clipboard.SetText(dataBuilder.ToString());
        }

        private void button6_Click(object sender, EventArgs e)
        {
            IDataObject dataObject = Clipboard.GetDataObject();


            if (dataObject.GetDataPresent(DataFormats.StringFormat))
            {
                string clipboardData = (string)dataObject.GetData(DataFormats.StringFormat);
                MessageBox.Show(clipboardData);
            }
        }
    }
}
