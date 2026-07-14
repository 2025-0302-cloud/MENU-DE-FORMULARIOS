using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm1 : Form
    {
        public Frm1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double tarifa, horastrabajadas, horasextra, salario, tarifaextra;
            horastrabajadas = double.Parse(txthoras.Text);
            tarifa = double.Parse(txttarifa.Text);

            if (horastrabajadas <= 40 && horastrabajadas >= 0)
            {
                salario = horastrabajadas * tarifa;
                labelre.Text = ("el salario es: " + salario);
            }
            else if (horastrabajadas > 40)
            {
                horasextra = horastrabajadas - 40;
                tarifaextra = tarifa + 0.5 * tarifa;
                salario = horasextra * tarifaextra + 40 * tarifa;
                labelre.Text = ("el salario es: " + salario);
            }
            else
            {
                MessageBox.Show("Las horas trabajadas no pueden ser negativas");
            }
        }

        private void button2_Click(object sender, EventArgs e)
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
