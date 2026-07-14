using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm6 : Form
    {
        public Frm6()
        {
            InitializeComponent();
        }

        private void bcalcular_Click(object sender, EventArgs e)
        {
            int x, numero, suma;

            numero = int.Parse(txtn.Text);
            suma = 0;

            listboxn.Items.Clear();

            for (x = 1; x <= numero; x++)
            {
                suma += x;
                listboxn.Items.Add("n" + x + ": " + x);
            }

            labeln3.Text = "La suma de la serie es: " + suma;
        }

        private void blimpiar_Click(object sender, EventArgs e)
        {
            txtn.Clear();
            listboxn.Items.Clear();
            labeln3.Text = "";
            txtn.Focus();
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void labeln3_Click(object sender, EventArgs e)
        {

        }
    }
}
