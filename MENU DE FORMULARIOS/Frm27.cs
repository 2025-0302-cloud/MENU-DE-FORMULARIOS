using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm27 : Form
    {
        double caja = 371;
        double totalegresos = 0;
        double restocaja = 0;
        int cont = 0;
        public Frm27()
        {
            InitializeComponent();
        }

        private void bagregar_Click(object sender, EventArgs e)
        {
            double egreso;

            egreso = double.Parse(txtnum.Text);

            cont++;

            totalegresos += egreso;
            restocaja = caja - totalegresos;

            if (egreso == -1)
            {
                labelre.Text = "El total de egresos es: " + (totalegresos + 1);
                labelre2.Text = "Lo sobrante en caja es: " + (restocaja - 1);

                txtnum.Enabled = false;
                bagregar.Enabled = false;

                return;
            }

            labelegre.Text = "Ingrese " + (cont + 1) + " egreso:";
            txtnum.Clear();
            txtnum.Focus();
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
