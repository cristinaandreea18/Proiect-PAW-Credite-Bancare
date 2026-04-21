using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace proiectCrediteBancare2
{
    public partial class Form3 : Form
    {
        Graphics g;
        Bitmap bmp;
        public Form3()
        {
            InitializeComponent();
         
            bmp = new Bitmap(panel1.Width, panel1.Height);
            g = Graphics.FromImage(bmp);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
        }
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawImage(bmp, 0, 0);
        }

        

        private void generareDiagramăToolStripMenuItem_Click(object sender, EventArgs e)
        {
            float start = 0F;
            float stop;

            double[] amounts = new double[8];
            amounts[0] = Convert.ToDouble(tbMancare.Text);
            amounts[1] = Convert.ToDouble(tbCheltuieliCuLocuinta.Text);
            amounts[2] = Convert.ToDouble(tbTransport.Text);
            amounts[3] = Convert.ToDouble(tbServicii.Text);
            amounts[4] = Convert.ToDouble(tbUzCasnicSiIgiena.Text);
            amounts[5] = Convert.ToDouble(tbEducatieCultura.Text);
            amounts[6] = Convert.ToDouble(tbIngrijireSanatate.Text);
            amounts[7] = Convert.ToDouble(tbRecreereVacante.Text);

            double totalBudget = 0;
            for (int i = 0; i < 8; i++)
                totalBudget += amounts[i];


            double[] percentages = new double[8];
            for (int i = 0; i < 8; i++)
            {
                percentages[i] = (amounts[i] / totalBudget) * 100;
            }

            chart1.Series.Clear();
            chart1.Series.Add("Proportii Buget");
            string[] categories = { "Mancare", "Cheltuieli cu Locuinta", "Transport", "Servicii", "Uz Casnic si Igiena", "Educatie si Cultura", "Ingrijire si Sanatate", "Recreere si Vacante" };

            Color[] colors = { Color.Azure, Color.Orange, Color.Aquamarine, Color.Sienna, Color.BlueViolet, Color.SpringGreen, Color.Tomato, Color.Turquoise };

            for (int i = 0; i < 8; i++)
            {
                chart1.Series["Proportii Buget"].Points.AddXY(categories[i], percentages[i]);
                chart1.Series["Proportii Buget"].Points[i].Color = colors[i];
            }

            // Setarea opțiunilor pentru diagramă
            chart1.Series["Proportii Buget"].ChartType = SeriesChartType.Pie;
            chart1.Series["Proportii Buget"]["PieLabelStyle"] = "Outside";
            chart1.Series["Proportii Buget"]["PieLineColor"] = "Black";
            chart1.Series["Proportii Buget"].IsVisibleInLegend = true;
            chart1.Series["Proportii Buget"].Label = "#PERCENT{P0}";


            for (int i = 0; i < 8; i++)
            {
                stop = (float)(360F * amounts[i] / totalBudget);

                Pen pen = new Pen(colors[i], 3);
                Rectangle rec = new Rectangle(40, 40, 300, 150);
                g.DrawPie(pen, rec, start, stop);
                Brush br = new SolidBrush(colors[i]);
                g.FillPie(br, rec, start, stop);
                start += stop;
                panel1.Invalidate();
            }
        }
    }
}
