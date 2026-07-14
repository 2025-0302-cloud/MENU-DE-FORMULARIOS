using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm14 : Form
    {
        double suma = 0;
        int contador = 0;
        public Frm14()
        {
            InitializeComponent();
        }

        private void Frm14_Load(object sender, EventArgs e)
        {

        }

        private void bagregar_Click(object sender, EventArgs e)
        {
            double numero;

            numero = double.Parse(txtnum.Text);

            suma = suma + numero;
            contador++;

            txtnum.Clear();
            txtnum.Focus();

            if (contador == 100)
            {
                double media = Math.Round(suma / 100, 2);

                labelre.Text = "La media es: " + media;

                bagregar.Enabled = false;
            }
        }

        private void blimpiar_Click(object sender, EventArgs e)
        {
            suma = 0;
            contador = 0;

            txtnum.Clear();
            labelre.Text = "";

            bagregar.Enabled = true;

            txtnum.Focus();
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
