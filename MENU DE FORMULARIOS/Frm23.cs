using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm23 : Form
    {
        public Frm23()
        {
            InitializeComponent();
        }

        private void bcalcular_Click(object sender, EventArgs e)
        {
            double catetoa, catetob, hipotenusa;

            catetoa = double.Parse(txtnum.Text);
            catetob = double.Parse(txtnum2.Text);

            hipotenusa = Math.Round(
                Math.Pow(
                    Math.Pow(catetoa, 2) + Math.Pow(catetob, 2),
                    0.5),
                2);

            labelre.Text = "La hipotenusa es: " + hipotenusa;
        }

        private void blimpiar_Click(object sender, EventArgs e)
        {
            txtnum.Clear();
            txtnum2.Clear();
            labelre.Text = "";
            txtnum.Focus();
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
