using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm28 : Form
    {
        public Frm28()
        {
            InitializeComponent();
        }

        private void bcalcular_Click(object sender, EventArgs e)
        {
            double nota1, nota2, promedio;

            nota1 = double.Parse(txtnum.Text);
            nota2 = double.Parse(txtnum2.Text);

            promedio = (nota1 + nota2) / 2;

            if (nota1 >= 0 && nota1 <= 20 && nota2 >= 0 && nota2 <= 20)
            {
                labelre.Text = "Promedio: " + promedio;

                if (promedio >= 10.5 && promedio <= 20)
                {
                    labelre2.Text = "Aprobado";
                }
                else
                {
                    labelre2.Text = "Desaprobado";
                }
            }
            else
            {
                MessageBox.Show(
                    "ERROR... Las notas ingresadas no se encuentran en la escala vigesimal (0-20)",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void blimpiar_Click(object sender, EventArgs e)
        {
            txtnum.Clear();
            txtnum2.Clear();

            labelre.Text = "";
            labelre2.Text = "";

            txtnum.Focus();
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
