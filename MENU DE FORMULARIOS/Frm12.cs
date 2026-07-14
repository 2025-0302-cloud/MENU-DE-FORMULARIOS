using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm12 : Form
    {
        int contador = 0;
        int pares = 0;
        int impares = 0;
        int positivos = 0;
        int negativos = 0;
        public Frm12()
        {
            InitializeComponent();
        }

        private void Frm12_Load(object sender, EventArgs e)
        {

        }

        private void bagregar_Click(object sender, EventArgs e)
        {
            int numero = int.Parse(txtnum.Text);

            contador++;

            if (numero % 2 == 0)
                pares++;
            else
                impares++;

            if (numero > 0)
                positivos++;
            else
                negativos++;

            txtnum.Clear();
            txtnum.Focus();

            labelnum.Text = "Número (" + (contador + 1) + " de 50)";

            if (contador == 50)
            {
                labelpar.Text = "Pares: " + pares;
                labelimpar.Text = "Impares: " + impares;
                labelposi.Text = "Positivos: " + positivos;
                labelnega.Text = "Negativos: " + negativos;

                bagregar.Enabled = false;

                MessageBox.Show("Se procesaron los 50 números.");
            }
        }

        private void breiniciar_Click(object sender, EventArgs e)
        {
            contador = 0;
            pares = 0;
            impares = 0;
            positivos = 0;
            negativos = 0;

            labelnum.Text = "Número (1 de 50)";
            labelpar.Text = "Pares: 0";
            labelimpar.Text = "Impares: 0";
            labelposi.Text = "Positivos: 0";
            labelposi.Text = "Negativos: 0";

            txtnum.Clear();
            txtnum.Focus();

            bagregar.Enabled = true;
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
