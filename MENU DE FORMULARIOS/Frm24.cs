using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm24 : Form
    {
        public Frm24()
        {
            InitializeComponent();
        }

        private void bcalcular_Click(object sender, EventArgs e)
        {
            double pi, radio, area, volumen, longitud;

            pi = 3.14;

            radio = double.Parse(txtnum.Text);

            longitud = 2 * pi * radio;
            area = Math.Round(pi * Math.Pow(radio, 2), 2);
            volumen = Math.Round((4 / 3) * pi * Math.Pow(radio, 3), 2);

            labellon.Text = "Longitud: " + longitud;
            labelarea.Text = "Area: " + area;
            labelvol.Text = "Volumen: " + volumen;
        }

        private void blimpiar_Click(object sender, EventArgs e)
        {
            txtnum.Clear();

            labellon.Text = "";
            labelarea.Text = "";
            labelvol.Text = "";

            txtnum.Focus();
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
