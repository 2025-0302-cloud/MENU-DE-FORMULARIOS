using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm4 : Form
    {
        public Frm4()
        {
            InitializeComponent();
        }

        private void bcalcular_Click(object sender, EventArgs e)
        {
            int tiemposegundos, minutos, segundosrestantes;

            tiemposegundos = int.Parse(txttiempo.Text);

            if (tiemposegundos < 60 && tiemposegundos > 0)
            {
                segundosrestantes = 60 - tiemposegundos;

                labelre.Text =
                    "Le falta " + segundosrestantes +
                    " segundos para convertirse en minuto.";
            }
            else if (tiemposegundos >= 60)
            {
                minutos = tiemposegundos / 60;
                segundosrestantes = tiemposegundos % 60;

                labelre.Text =
                    "Equivale a " + minutos +
                    " minuto(s) y le faltan " +
                    segundosrestantes +
                    " segundo(s) para convertirse en otro minuto.";
            }
            else
            {
                MessageBox.Show("La cantidad de segundos debe ser un número positivo.");
            }
        }

        private void blimpiar_Click(object sender, EventArgs e)
        {
            txttiempo.Clear();
            labelre.Text = "";
            txttiempo.Focus();
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
