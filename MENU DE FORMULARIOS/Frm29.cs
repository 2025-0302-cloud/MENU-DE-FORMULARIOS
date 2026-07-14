using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm29 : Form
    {
        string deporte;
        int vole, fut, aje, basq, c;
        public Frm29()
        {
            InitializeComponent();
        }

        private void bagregar_Click(object sender, EventArgs e)
        {
            deporte = txtdepo.Text.ToLower();

            if (deporte == "voley")
            {
                vole++;
            }
            else if (deporte == "futbol")
            {
                fut++;
            }
            else if (deporte == "basquet")
            {
                basq++;
            }
            else if (deporte == "ajedrez")
            {
                aje++;
            }
            else
            {
                MessageBox.Show("Error, deporte no válido");
                return;
            }

            c++;

            txtdepo.Clear();

            if (c <= 400)
            {
                labelalum.Text = "Alumno N°: " + c;
            }
            else
            {
                labelvol.Text = "Voley: " + vole;
                labelfut.Text = "Fútbol: " + fut;
                labelbas.Text = "Básquet: " + basq;
                labelaje.Text = "Ajedrez: " + aje;

                bagregar.Enabled = false;
            }
        }

        private void Frm29_Load(object sender, EventArgs e)
        {
            vole = 0;
            fut = 0;
            aje = 0;
            basq = 0;
            c = 1;
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
