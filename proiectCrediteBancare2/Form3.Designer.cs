namespace proiectCrediteBancare2
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.label5 = new System.Windows.Forms.Label();
            this.tbCheltuieliCuLocuinta = new System.Windows.Forms.TextBox();
            this.tbTransport = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbMancare = new System.Windows.Forms.TextBox();
            this.tbServicii = new System.Windows.Forms.TextBox();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tbRecreereVacante = new System.Windows.Forms.TextBox();
            this.tbIngrijireSanatate = new System.Windows.Forms.TextBox();
            this.tbUzCasnicSiIgiena = new System.Windows.Forms.TextBox();
            this.tbEducatieCultura = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.generareDiagramăToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.panel1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.CadetBlue;
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(457, 155);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(191, 16);
            this.label5.TabIndex = 1;
            this.label5.Text = "Produse de uz casnic si igiena:";
            // 
            // tbCheltuieliCuLocuinta
            // 
            this.tbCheltuieliCuLocuinta.Location = new System.Drawing.Point(653, 93);
            this.tbCheltuieliCuLocuinta.Name = "tbCheltuieliCuLocuinta";
            this.tbCheltuieliCuLocuinta.Size = new System.Drawing.Size(100, 22);
            this.tbCheltuieliCuLocuinta.TabIndex = 2;
            // 
            // tbTransport
            // 
            this.tbTransport.Location = new System.Drawing.Point(653, 65);
            this.tbTransport.Name = "tbTransport";
            this.tbTransport.Size = new System.Drawing.Size(100, 22);
            this.tbTransport.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.CadetBlue;
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(458, 71);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Transport";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.CadetBlue;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(457, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "Mancare";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.CadetBlue;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(458, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(130, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "Cheltuieli cu locuinta:";
            // 
            // tbMancare
            // 
            this.tbMancare.Location = new System.Drawing.Point(653, 37);
            this.tbMancare.Name = "tbMancare";
            this.tbMancare.Size = new System.Drawing.Size(100, 22);
            this.tbMancare.TabIndex = 8;
            // 
            // tbServicii
            // 
            this.tbServicii.Location = new System.Drawing.Point(653, 121);
            this.tbServicii.Name = "tbServicii";
            this.tbServicii.Size = new System.Drawing.Size(100, 22);
            this.tbServicii.TabIndex = 9;
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(409, 261);
            this.chart1.Name = "chart1";
            this.chart1.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.SeaGreen;
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(391, 189);
            this.chart1.TabIndex = 10;
            this.chart1.Text = "chart1";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tbRecreereVacante);
            this.panel1.Controls.Add(this.tbIngrijireSanatate);
            this.panel1.Controls.Add(this.tbUzCasnicSiIgiena);
            this.panel1.Controls.Add(this.tbEducatieCultura);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.chart1);
            this.panel1.Controls.Add(this.tbServicii);
            this.panel1.Controls.Add(this.tbTransport);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.tbCheltuieliCuLocuinta);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.tbMancare);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.menuStrip1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 450);
            this.panel1.TabIndex = 12;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.Form1_Paint);
            // 
            // tbRecreereVacante
            // 
            this.tbRecreereVacante.Location = new System.Drawing.Point(653, 233);
            this.tbRecreereVacante.Name = "tbRecreereVacante";
            this.tbRecreereVacante.Size = new System.Drawing.Size(100, 22);
            this.tbRecreereVacante.TabIndex = 21;
            // 
            // tbIngrijireSanatate
            // 
            this.tbIngrijireSanatate.Location = new System.Drawing.Point(653, 205);
            this.tbIngrijireSanatate.Name = "tbIngrijireSanatate";
            this.tbIngrijireSanatate.Size = new System.Drawing.Size(100, 22);
            this.tbIngrijireSanatate.TabIndex = 20;
            // 
            // tbUzCasnicSiIgiena
            // 
            this.tbUzCasnicSiIgiena.Location = new System.Drawing.Point(653, 149);
            this.tbUzCasnicSiIgiena.Name = "tbUzCasnicSiIgiena";
            this.tbUzCasnicSiIgiena.Size = new System.Drawing.Size(100, 22);
            this.tbUzCasnicSiIgiena.TabIndex = 19;
            // 
            // tbEducatieCultura
            // 
            this.tbEducatieCultura.Location = new System.Drawing.Point(653, 177);
            this.tbEducatieCultura.Name = "tbEducatieCultura";
            this.tbEducatieCultura.Size = new System.Drawing.Size(100, 22);
            this.tbEducatieCultura.TabIndex = 18;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.CadetBlue;
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(457, 239);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(131, 16);
            this.label8.TabIndex = 17;
            this.label8.Text = "Recreere si vacante:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.CadetBlue;
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(457, 211);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(108, 16);
            this.label7.TabIndex = 16;
            this.label7.Text = "Ingrijire sanatate:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.CadetBlue;
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(457, 183);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(118, 16);
            this.label6.TabIndex = 15;
            this.label6.Text = "Educatie si cultura:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.CadetBlue;
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(457, 127);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 16);
            this.label4.TabIndex = 14;
            this.label4.Text = "Servicii:";
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.generareDiagramăToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 22;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // generareDiagramăToolStripMenuItem
            // 
            this.generareDiagramăToolStripMenuItem.Name = "generareDiagramăToolStripMenuItem";
            this.generareDiagramăToolStripMenuItem.Size = new System.Drawing.Size(151, 24);
            this.generareDiagramăToolStripMenuItem.Text = "Generare diagramă";
            this.generareDiagramăToolStripMenuItem.Click += new System.EventHandler(this.generareDiagramăToolStripMenuItem_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkCyan;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form3";
            this.Text = "Form3";
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbCheltuieliCuLocuinta;
        private System.Windows.Forms.TextBox tbTransport;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbMancare;
        private System.Windows.Forms.TextBox tbServicii;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox tbRecreereVacante;
        private System.Windows.Forms.TextBox tbIngrijireSanatate;
        private System.Windows.Forms.TextBox tbUzCasnicSiIgiena;
        private System.Windows.Forms.TextBox tbEducatieCultura;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem generareDiagramăToolStripMenuItem;
    }
}