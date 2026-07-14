using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm20 : Form
    {
        int c = 0;
        public Frm20()
        {
            InitializeComponent();
        }

        private void bcalcular_Click(object sender, EventArgs e)
        {
            double numero, cubo, raizcuadrada;

            numero = double.Parse(txtnum.Text);

            if (numero != 0)
            {
                c++;

                labelpro.Text = "Proceso N° " + c;

                cubo = Math.Pow(numero, 3);
                raizcuadrada = Math.Round(Math.Sqrt(numero), 2);

                labelcubo.Text = cubo.ToString();
                labelraiz.Text = raizcuadrada.ToString();

                txtnum.Clear();
                txtnum.Focus();
            }
            else
            {
                MessageBox.Show("FINAL DEL PROCESO");

                c = 0;

                labelpro.Text = "";
                labelcubo.Text = "";
                labelraiz.Text = "";
                txtnum.Clear();
            }
        }

        private void blimpiar_Click(object sender, EventArgs e)
        {
            txtnum.Clear();
            labelpro.Text = "";
            labelcubo.Text = "";
            labelraiz.Text = "";

            c = 0;

            txtnum.Focus();
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
