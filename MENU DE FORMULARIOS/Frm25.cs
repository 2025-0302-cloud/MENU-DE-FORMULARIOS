using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm25 : Form
    {
        double total = 0;
        int c = 1;
        public Frm25()
        {
            InitializeComponent();
        }

        private void bagregar_Click(object sender, EventArgs e)
        {
            double consumo, descuento;

            consumo = double.Parse(txtnum.Text);

            if (consumo > 130)
            {
                descuento = consumo * 0.15;
            }
            else
            {
                descuento = 0;
            }

            consumo = consumo - descuento;
            total += consumo;

            labelre.Text = total.ToString();

            c++;

            txtnum.Clear();
            txtnum.Focus();

            if (c > 130)
            {
                bagregar.Enabled = false;
                MessageBox.Show("FIN DEL PROCESO\n\nTotal de consumos: " + total);
            }
        }

        private void bterminar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("El total de los consumos es: " + total);
        }

        private void blimpiar_Click(object sender, EventArgs e)
        {
            total = 0;
            c = 1;

            txtnum.Clear();

            labelre.Text = "0.00";

            bagregar.Enabled = true;

            txtnum.Focus();
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
