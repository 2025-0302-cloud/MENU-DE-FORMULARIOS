using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm13 : Form
    {
        public Frm13()
        {
            InitializeComponent();
        }

        private void bcalcular_Click(object sender, EventArgs e)
        {
            int numero, factorial, i;

            numero = int.Parse(txtnum.Text);

            factorial = 1;

            for (i = 1; i <= numero; i++)
            {
                factorial = factorial * i;
            }

            labelre.Text = numero + "! = " + factorial;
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

        private void Frm13_Load(object sender, EventArgs e)
        {

        }
    }
}