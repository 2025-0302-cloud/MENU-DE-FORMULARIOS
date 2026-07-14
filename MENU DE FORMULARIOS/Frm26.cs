using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm26 : Form
    {
        public Frm26()
        {
            InitializeComponent();
        }

        private void bcalcular_Click(object sender, EventArgs e)
        {
            int numero, suma, x;

            suma = 0;

            numero = int.Parse(txtnum.Text);

            if (numero < 8)
            {
                labelre.Text = "Error: el número ingresado es menor a 8";
            }
            else
            {
                for (x = 8; x <= numero; x++)
                {
                    suma += x;
                }

                labelre.Text = "La suma de la serie de rango 8 hasta "
                                    + numero + " con un incremento de 1 es: " + suma;
            }
        }

        private void blimpiar_Click(object sender, EventArgs e)
        {
            txtnum.Clear();
            labelre.Text = "";
            txtnum.Focus();
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
