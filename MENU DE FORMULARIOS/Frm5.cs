using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm5 : Form
    {
        public Frm5()
        {
            InitializeComponent();
        }

        private void bcalcular_Click(object sender, EventArgs e)
        {
            int tiempo, dias, horas, minutos, x;

            tiempo = int.Parse(txttiempo.Text);

            if (tiempo >= 0)
            {
                dias = (tiempo - (tiempo % 60)) / 1440;
                x = tiempo % 1440;
                horas = (x - (x % 60)) / 60;
                minutos = x % 60;

                labeldias.Text = "Días: " + dias;
                labelhoras.Text = "Horas: " + horas;
                labelminutos.Text = "Minutos: " + minutos;
            }
            else
            {
                MessageBox.Show("El tiempo no puede ser negativo");
            }
        }

        private void blimpiar_Click(object sender, EventArgs e)
        {
            txttiempo.Clear();
            labeldias.Text = "Dias:";
            labelhoras.Text = "Horas:";
            labelminutos.Text = "Minutos:";
            txttiempo.Focus();
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
