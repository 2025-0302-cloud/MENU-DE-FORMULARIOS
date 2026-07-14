using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm2 : Form
    {
        public Frm2()
        {
            InitializeComponent();
        }

        private void bcalcular_Click(object sender, EventArgs e)
        {
            double sueldo, sueldoneto, descuento;
            sueldo = double.Parse(txtsueldo.Text);
            if (sueldo <= 1000 && sueldo >= 0)
            {
                descuento = sueldo * 0.1;
                sueldoneto = sueldo - descuento;

                labeldes.Text = "El descuento es: " + descuento;
                labelsueldo.Text = "El sueldo Neto es: " + sueldoneto;
            }
            else if (sueldo <= 2000 && sueldo >= 0)
            {
                descuento = (sueldo - 1000) * 0.05 + (1000 * 0.1);
                sueldoneto = sueldo - descuento;

                labeldes.Text = "El descuento es: " + descuento;
                labelsueldo.Text = "El sueldo Neto es: " + sueldoneto;
            }
            else if (sueldo > 2000)
            {
                descuento = (sueldo - 2000) * 0.03 + (1000 * 0.05) + (1000 * 0.10);
                sueldoneto = sueldo - descuento;

                labeldes.Text = "El descuento es: " + descuento;
                labelsueldo.Text = "El sueldo Neto es: " + sueldoneto;
            }
            else
            {
                MessageBox.Show("error el sueldo no puede ser negativo");
            }
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void blimpiar_Click(object sender, EventArgs e)
        {
            txtsueldo.Clear();
            labeldes.Text = "";
            labelsueldo.Text = "";
        }

        private void labelre_Click(object sender, EventArgs e)
        {

        }
    }
}
