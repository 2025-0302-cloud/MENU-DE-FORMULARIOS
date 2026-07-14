using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm15 : Form
    {
        public Frm15()
        {
            InitializeComponent();
        }

        private void bcalcular_Click(object sender, EventArgs e)
        {
            int suma, producto, x;

            suma = 0;
            producto = 1;

            for (x = 20; x <= 30; x = x + 2)
            {
                suma = suma + x;
                producto = producto * x;
            }

            labelre.Text = "La suma es: " + suma;
            labelre2.Text = "El producto es: " + producto;
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
