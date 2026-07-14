using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm9 : Form
    {
        double promedio, ca, cd, x;
        double nota, acumuladasdesapro, acumuladasapro, acumuladas;
        double promedioaprobadas, promediodesaprobadas;
        public Frm9()
        {
            InitializeComponent();
        }

        private void Frm9_Load(object sender, EventArgs e)
        {

        }

        private void bagregar_Click(object sender, EventArgs e)
        {
            nota = double.Parse(txtnotas.Text);

            if (nota <= 10.5 && nota >= 0)
            {
                cd++;
                acumuladasdesapro += nota;
            }
            else if (nota > 10.5 && nota <= 20)
            {
                ca++;
                acumuladasapro += nota;
            }

            acumuladas += nota;
            x = ca + cd;

            if (ca > 0)
                promedioaprobadas = Math.Round(acumuladasapro / ca, 1);

            if (cd > 0)
                promediodesaprobadas = Math.Round(acumuladasdesapro / cd, 1);

            promedio = Math.Round(acumuladas / x, 1);

            txtnotas.Clear();
            txtnotas.Focus();
        }

        private void bfina_Click(object sender, EventArgs e)
        {
            labelca.Text = ca.ToString();
            labelcd.Text = cd.ToString();

            labelpa.Text = promedioaprobadas.ToString();
            labelpd.Text = promediodesaprobadas.ToString();

            labelpg.Text = promedio.ToString();
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void blimpiar_Click(object sender, EventArgs e)
        {
            txtnotas.Clear();
            labelca.Text = "0";
            labelcd.Text = "0";
            labelpa.Text = "0";
            labelpd.Text = "0";
            labelpg.Text = "0";
            txtnotas.Focus();
        }
    }
}
