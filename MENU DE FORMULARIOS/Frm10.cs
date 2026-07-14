using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm10 : Form
    {
        public Frm10()
        {
            InitializeComponent();
        }

        private void bcalcular_Click(object sender, EventArgs e)
        {
            int numero, suma, residuo;

            suma = 0;

            numero = int.Parse(txtnum.Text);

            do
            {
                residuo = numero % 10;
                suma = suma + residuo;
                numero = (numero - (numero % 10)) / 10;
            }
            while (numero != 0);

            labelre.Text = "La suma de los dígitos es: " + suma;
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
