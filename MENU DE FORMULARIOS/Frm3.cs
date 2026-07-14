using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm3 : Form
    {
        public Frm3()
        {
            InitializeComponent();
        }

        private void bcalcular_Click(object sender, EventArgs e)
        {

            double monto, descuento;

            monto = double.Parse(txtcompra.Text);

            if (monto > 100)
            {
                descuento = monto * 0.10;
                labelre.Text = "El monto " + monto +
                                    " tiene un descuento de " + descuento;
            }
            else if (monto > 0)
            {
                descuento = monto * 0.20;
                labelre.Text = "El monto " + monto +
                                    " tiene un descuento de " + descuento;
            }
            else
            {
                MessageBox.Show("Error: el monto no puede ser negativo");
            }
        }

        private void blimpiar_Click(object sender, EventArgs e)
        {
            txtcompra.Clear();
            labelre.Text = "";
            txtcompra.Focus();
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}