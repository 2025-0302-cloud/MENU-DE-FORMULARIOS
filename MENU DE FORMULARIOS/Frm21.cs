using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm21 : Form
    {
        double c = 0;
        public Frm21()
        {
            InitializeComponent();
        }

        private void bcalcular_Click(object sender, EventArgs e)
        {
            double num1, num2, suma, resta, multiplicacion, division;

            c++;

            labelpro.Text = "Proceso N° " + c;

            num1 = double.Parse(txtnum.Text);

            if (num1 != 0)
            {
                num2 = double.Parse(txtnum2.Text);

                suma = num1 + num2;
                resta = num1 - num2;
                multiplicacion = num1 * num2;
                division = Math.Round(num1 / num2, 2);

                labelsuma.Text = suma.ToString();
                labelresta.Text = resta.ToString();
                labelmulti.Text = multiplicacion.ToString();
                labeldivi.Text = division.ToString();
            }
            else
            {
                MessageBox.Show("FINAL DEL PROCESO");
                this.Close();
            }
        }

        private void blimpiar_Click(object sender, EventArgs e)
        {
            txtnum.Clear();
            txtnum2.Clear();

            labelsuma.Text = "";
            labelresta.Text = "";
            labelmulti.Text = "";
            labeldivi.Text = "";

            txtnum.Focus();
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
