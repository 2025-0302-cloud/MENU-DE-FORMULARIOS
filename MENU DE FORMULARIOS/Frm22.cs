using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm22 : Form
    {
        public Frm22()
        {
            InitializeComponent();
        }

        private void bcalcular_Click(object sender, EventArgs e)
        {
            double ladoa, ladob, ladoc, sm, areatriangulo;

            ladoa = double.Parse(txtladoa.Text);
            ladob = double.Parse(txtladob.Text);
            ladoc = double.Parse(txtladoc.Text);

            sm = (ladoa + ladob + ladoc) / 2;

            areatriangulo = Math.Round(
                Math.Pow(sm * (sm - ladoa) * sm * (sm - ladob) * sm * (sm - ladoc), 0.5));

            labelre.Text = "El area del triángulo es: " + areatriangulo;
        }

        private void blimpiar_Click(object sender, EventArgs e)
        {
            txtladoa.Clear();
            txtladob.Clear();
            txtladoc.Clear();
            labelre.Text = "";
            txtladoa.Focus();
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
