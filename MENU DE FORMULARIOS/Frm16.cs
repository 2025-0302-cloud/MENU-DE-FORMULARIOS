using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm16 : Form
    {
        public Frm16()
        {
            InitializeComponent();
        }

        private void bcomprobar_Click(object sender, EventArgs e)
        {
            string caracter = txtletra.Text.ToLower();

            if (caracter == "")
                return;

            lbhistorial.Items.Add("Ingrese caracter: " + caracter);

            if (caracter == "a" ||
                caracter == "e" ||
                caracter == "i" ||
                caracter == "o" ||
                caracter == "u")
            {
                lbhistorial.Items.Add("");
                lbhistorial.Items.Add("La primera vocal ingresada fue: " + caracter);

                bingresar.Enabled = false;
            }

            txtletra.Clear();
            txtletra.Focus();
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void blimpiar_Click(object sender, EventArgs e)
        {
            lbhistorial.Items.Clear();
            txtletra.Clear();
            txtletra.Focus();
        }
    }
}
