using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;

namespace PracticeExam
{
    public partial class Form1 : Form
    {
        List <long> numeros = new List<long>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            btnGenerar.Enabled = false;
            long num = long.Parse(tbCantidad.Text);
            Random rdn = new Random();
            numeros.Clear();
            Stopwatch sw = new Stopwatch();
            lblTiempoIni.Text = "Tiempo de inicio: " + DateTime.Now.ToString("HH:mm:ss");
            sw.Start();
            for (int i = 0; i< num; i++)
            {
                numeros.Add(rdn.Next(1, 100));
            }
            lstDatos.DataSource = null;
            lstDatos.DataSource = numeros;
            sw.Stop();
            lblTiempoFin.Text = "Tiempo de fin: " + DateTime.Now.ToString("HH:mm:ss");
            lblDuracion.Text = "Duración: " + sw.ElapsedMilliseconds/1000.0000 + " segundos";
            btnGenerar.Enabled = true;
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            btnOrdenar.Enabled = false;
            long num = long.Parse(tbCantidad.Text);
            Stopwatch sw = new Stopwatch();
            lblTiempoIni.Text = "Tiempo de inicio: " + DateTime.Now.ToString("HH:mm:ss");
            sw.Start();
            for (int i = 0; i < num; i++)
            {
                for (int j = i + 1 ; j < num; j++)
                {
                    if (numeros[j] < numeros[i])
                    {
                        long temp = numeros[j];
                        numeros[j] = numeros[i];
                        numeros[i] = temp;
                    }
                }
            }
            lstOrdenada.DataSource = null;
            lstOrdenada.DataSource = numeros;
            sw.Stop();
            lblTiempoFin.Text = "Tiempo de fin: " + DateTime.Now.ToString("HH:mm:ss");
            lblDuracion.Text = "Duración: " + sw.ElapsedMilliseconds / 1000 + " segundos";
            btnOrdenar.Enabled = true;
        }
    }
}
