using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm7 : Form
    {
        double suma = 0;
        int trabajadoractual = 1;
        int numerotrabajadores = 0;
        public Frm7()
        {
            InitializeComponent();
        }

        private void biniciar_Click(object sender, EventArgs e)
        {
            numerotrabajadores = int.Parse(txtcantidad.Text);

            trabajadoractual = 1;
            suma = 0;

            labeltra2.Text = "Trabajador #" + trabajadoractual;
            labeltotal.Text = "Total acumulado: 0";
        }

        private void bagregar_Click(object sender, EventArgs e)
        {
            double horastrabajadas, tarifa, salario;

            horastrabajadas = double.Parse(txthoras.Text);
            tarifa = double.Parse(txttarifa.Text);

            salario = horastrabajadas * tarifa;

            suma += salario;

            if (trabajadoractual < numerotrabajadores)
            {
                trabajadoractual++;

                labeltra2.Text = "Trabajador #" + trabajadoractual;

                txthoras.Clear();
                txttarifa.Clear();

                txthoras.Focus();
            }
            else
            {
                MessageBox.Show("La suma de los salarios es: " + suma);
            }
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void blimpiar_Click(object sender, EventArgs e)
        {
            txtcantidad.Clear();
            txthoras.Clear();
            txttarifa.Clear();
            labeltotal.Text = "Total acumulado: 0";
            txtcantidad.Focus();
        }
    }
}
