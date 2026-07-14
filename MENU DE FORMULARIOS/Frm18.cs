using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm18 : Form
    {
        public Frm18()
        {
            InitializeComponent();
        }

        private void bcalcular_Click(object sender, EventArgs e)
        {
            double coefA, coefB, coefC;
            double disc, s1, s2, s3;
            double raiz1, raiz2, raizima1, raizima2;

            coefA = double.Parse(txtcoea.Text);
            coefB = double.Parse(txtcoeb.Text);
            coefC = double.Parse(txtcoec.Text);

            disc = Math.Pow(coefB, 2) - 4 * coefA * coefC;

            if (coefA == 0)
            {
                labelre.Text = "Esta no es una ecuación cuadrática.\nEl coeficiente A debe ser diferente de 0.";
            }
            else if (disc > 0)
            {
                s1 = Math.Round((-coefB + Math.Sqrt(disc)) / (2 * coefA), 2);
                s2 = Math.Round((-coefB - Math.Sqrt(disc)) / (2 * coefA), 2);

                labelre.Text =
                    "Discriminante positivo\n\n" +
                    "x1 = " + s1 +
                    "\nx2 = " + s2;
            }
            else if (disc == 0)
            {
                s3 = Math.Round((-coefB / (2 * coefA)), 2);

                labelre.Text =
                    "Discriminante igual a 0\n\n" +
                    "x = " + s3;
            }
            else
            {
                raiz1 = Math.Round(-coefB / (2 * coefA), 3);
                raizima1 = Math.Round(Math.Sqrt((4 * coefA * coefC) - Math.Pow(coefB, 2)) / (2 * coefA), 4);

                raiz2 = Math.Round(-coefB / (2 * coefA), 3);
                raizima2 = Math.Round(-Math.Sqrt((4 * coefA * coefC) - Math.Pow(coefB, 2)) / (2 * coefA), 4);

                labelre.Text =
                    "Discriminante negativo\n\n" +
                    "x1 = " + raiz1 + " + i(" + raizima1 + ")" +
                    "\nx2 = " + raiz2 + " + i(" + raizima2 + ")";
            }
        }

        private void blimpiar_Click(object sender, EventArgs e)
        {
            txtcoea.Clear();
            txtcoeb.Clear();
            txtcoec.Clear();
            labelre.Text = "";
            txtcoea.Focus();
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
