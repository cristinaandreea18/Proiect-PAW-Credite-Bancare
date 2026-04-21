using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proiectCrediteBancare2
{
    public partial class Form4 : Form
    {
        Graphics gr;
        string[] vec = new string[6];
        int nrElem = 0;
        bool vb = false;
        public Form4()
        {
            InitializeComponent();
            gr = panel2.CreateGraphics();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (tbUltimaLuna.Text == "")
                errorProvider1.SetError(tbUltimaLuna, "Introduceti ultima luna de valabilitate a cardului!");
            else
                if (tbAnExpirare.Text == "")
                errorProvider1.SetError(tbAnExpirare, "Introduceti anul in care expira cardul!");
            else
            {
                errorProvider1.Clear();
                try
                {
                    string fisier = "card.txt";

                    string[] linii = File.ReadAllLines(fisier);

                    if (linii.Length >= 5)
                    {
                        linii[linii.Length - 2] = tbUltimaLuna.Text;
                        linii[linii.Length - 1] = tbAnExpirare.Text;
                    }
                    else
                    {
                        using (StreamWriter sw = File.AppendText(fisier))
                        {
                            sw.WriteLine(tbUltimaLuna.Text);
                            sw.WriteLine(tbAnExpirare.Text);
                        }
                    }

                    MessageBox.Show("Datele au fost actualizate cu succes!");

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    tbUltimaLuna.Clear();
                    tbAnExpirare.Clear();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            StreamReader sr = new StreamReader("card.txt");
            string linie = null;
            while ((linie = sr.ReadLine()) != null)
            {
                vec[nrElem] = linie;
                nrElem++;
                vb = true;
            }
            sr.Close();
            panel2.Invalidate();
        }

        private void tbUltimaLuna_Validating(object sender, CancelEventArgs e)
        {
            if (tbUltimaLuna.Text.Length > 2 || Convert.ToInt32(tbUltimaLuna.Text) > 12)
                MessageBox.Show("Luna trebuie sa fie un numar de maxim 2 cifre in intervalul 1- 12!");
        }

        private void tbUltimaLuna_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar == (char)8)
                e.Handled = false;
            else
                e.Handled = true;
        }

        private void tbAnExpirare_Validating(object sender, CancelEventArgs e)
        {
            if (tbAnExpirare.Text.Length > 4)
                MessageBox.Show("Anul trebuie sa fie un numar de maxim 4 cifre!");
        }

        private void tbAnExpirare_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar == (char)8)
                e.Handled = false;
            else
                e.Handled = true;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            if (vb)
            {
                Rectangle rec = new Rectangle(190, 50, 200, 150);
                Pen pen = new Pen(Color.White, 3);
                gr.DrawRectangle(pen, rec);

                Brush br = new SolidBrush(Color.Teal);
                gr.FillRectangle(br, rec);

                int x = 200;
                int y = 50;
                int inaltime = 30;

                Font font = new Font("Arial", 12);
                SolidBrush brush = new SolidBrush(Color.White);

                gr.DrawString(vec[0], font, brush, x, y + 10);

                string caleImagineCip = "cip.PNG";
                Image imagineCip = Image.FromFile(caleImagineCip);
                Image imagineCip2 = new Bitmap(imagineCip, 25, 25);
                gr.DrawImage(imagineCip2, new Rectangle(205, 85, 25, 25));

                string numarCard = vec[1];

                for (int i = 0; i < numarCard.Length; i += 4)
                {
                    string grup = numarCard.Substring(i, 4);
                    gr.DrawString(grup, font, brush, x, y + 2 * inaltime);
                    x += 45;
                }
                x = 200;
                string luna = vec[3];
                string an = vec[4];
                gr.DrawString(luna + "/" + an, font, brush, x + 50, y + 3 * inaltime);

                gr.DrawString(vec[2], font, brush, x + 20, y + 4 * inaltime);
               
            }
        }
        
        private void pd_print(object sender,PrintPageEventArgs e)
        {
            if (vb)
            {
                Graphics gr = e.Graphics;
                Rectangle rec = new Rectangle(190, 50, 200, 150);
                Pen pen = new Pen(Color.White, 3);
                gr.DrawRectangle(pen, rec);

                Brush br = new SolidBrush(Color.Teal);
                gr.FillRectangle(br, rec);

                int x = 200;
                int y = 50;
                int inaltime = 30;

                Font font = new Font("Arial", 12);
                SolidBrush brush = new SolidBrush(Color.White);

                gr.DrawString(vec[0], font, brush, x, y + 10);

                string caleImagineCip = "cip.PNG";
                Image imagineCip = Image.FromFile(caleImagineCip);
                Image imagineCip2 = new Bitmap(imagineCip, 25, 25);
                gr.DrawImage(imagineCip2, new Rectangle(205, 85, 25, 25));

                string numarCard = vec[1];

                for (int i = 0; i < numarCard.Length; i += 4)
                {
                    string grup = numarCard.Substring(i, 4);
                    gr.DrawString(grup, font, brush, x, y + 2 * inaltime);
                    x += 45;
                }
                x = 200;
                string luna = vec[3];
                string an = vec[4];
                gr.DrawString(luna + "/" + an, font, brush, x + 50, y + 3 * inaltime);

                gr.DrawString(vec[2], font, brush, x + 20, y + 4 * inaltime);
            }
        }

        private void previzualizareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += new PrintPageEventHandler(pd_print);
            PrintPreviewDialog dlg = new PrintPreviewDialog();
            dlg.Document = pd;
            dlg.ShowDialog();
        }
    }
}
