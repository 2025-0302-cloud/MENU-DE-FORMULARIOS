using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm11 : Form
    {
        public Frm11()
        {
            InitializeComponent();
        }

        private void bcalcular_Click(object sender, EventArgs e)
        {
            double precio, numeroarticulos, precioventa;
            double descuento, preciobruto, iva, totalpagar;

            precio = double.Parse(txtprecio.Text);
            numeroarticulos = double.Parse(txtnumar.Text);

            precioventa = precio * numeroarticulos;
            iva = Math.Round(precioventa * 0.15, 2);
            preciobruto = precioventa + iva;

            if (preciobruto >= 50)
            {
                descuento = Math.Round((preciobruto * 5) / 100, 2);
            }
            else
            {
                descuento = 0;
            }

            totalpagar = preciobruto - descuento;

            labelpv.Text = precioventa.ToString();
            labeliva.Text = iva.ToString();
            labelpb.Text = preciobruto.ToString();
            labeldes.Text = descuento.ToString();
            labeltotal.Text = totalpagar.ToString();
        }

        private void blimpiar_Click(object sender, EventArgs e)
        {
            txtprecio.Clear();
            txtnumar.Clear();

            labelpv.Text = "";
            labeliva.Text = "";
            labelpb.Text = "";
            labeldes.Text = "";
            labeltotal.Text = "";

            txtprecio.Focus();
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
