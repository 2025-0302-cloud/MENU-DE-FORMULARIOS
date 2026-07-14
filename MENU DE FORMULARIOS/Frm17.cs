using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm17 : Form
    {
        public Frm17()
        {
            InitializeComponent();
        }

        private void bcalcular_Click(object sender, EventArgs e)
        {
            double numero, pf;

            numero = double.Parse(txtnum.Text);

            pf = Math.Truncate(numero);

            if (numero == pf)
                labelre.Text = "No tiene parte fraccionaria";
            else
                labelre.Text = "Tiene parte fraccionaria";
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
