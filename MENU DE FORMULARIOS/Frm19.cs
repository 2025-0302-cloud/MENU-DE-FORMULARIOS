using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm19 : Form
    {
        double c = 0;
        public Frm19()
        {
            InitializeComponent();
        }

        private void labelsuma_Click(object sender, EventArgs e)
        {

        }

        private void Frm19_Load(object sender, EventArgs e)
        {

        }

        private void bcalcular_Click(object sender, EventArgs e)
        {
            double num1, num2, suma, resta, multiplicacion, division;

            if (c >= 10)
            {
                MessageBox.Show("Final del proceso");
                return;
            }

            c++;

            labelpro.Text = "Proceso N°: " + c;

            num1 = double.Parse(txtnum.Text);
            num2 = double.Parse(txtnum2.Text);

            suma = num1 + num2;
            resta = num1 - num2;
            multiplicacion = num1 * num2;
            division = Math.Round(num1 / num2, 2);

            labelsuma.Text = "Suma: " + suma;
            labelresta.Text = "Resta: " + resta;
            labelmulti.Text = "Multiplicación: " + multiplicacion;
            labeldivi.Text = "División: " + division;


            txtnum.Clear();
            txtnum2.Clear();
            txtnum.Focus();

            if (c == 10)
            {
                MessageBox.Show("Final del proceso");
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
