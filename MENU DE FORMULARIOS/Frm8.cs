using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm8 : Form
    {
        public Frm8()
        {
            InitializeComponent();
        }

        private void bcalcular_Click(object sender, EventArgs e)
        {
            double horastrabajadas, tarifa, salario;

            horastrabajadas = double.Parse(txthoras.Text);
            tarifa = double.Parse(txttarifa.Text);

            salario = horastrabajadas * tarifa;

            labelre.Text = "El salario del trabajador es: " + salario;
        }

        private void blimpiar_Click(object sender, EventArgs e)
        {
            txthoras.Clear();
            txttarifa.Clear();
            labelre.Text = "";
            txthoras.Focus();
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
