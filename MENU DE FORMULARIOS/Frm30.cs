using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MENU_DE_FORMULARIOS
{
    public partial class Frm30 : Form
    {
        public Frm30()
        {
            InitializeComponent();
        }

        private void bveri_Click(object sender, EventArgs e)
        {
            string c1, c2, c3, c4, c5;

            c1 = txtc1.Text;

            if (c1 != "tienes")
            {
                labelre.Text = "TE EQUIVOCASTE DE FIESTA";
            }
            else
            {
                c2 = txtc2.Text;

                if (c2 != "que ser")
                {
                    labelre.Text = "TE EQUIVOCASTE DE FIESTA";
                }
                else
                {
                    c3 = txtc3.Text;

                    if (c3 != "invitado")
                    {
                        labelre.Text = "TE EQUIVOCASTE DE FIESTA";
                    }
                    else
                    {
                        c4 = txtc4.Text;

                        if (c4 != "para")
                        {
                            labelre.Text = "TE EQUIVOCASTE DE FIESTA";
                        }
                        else
                        {
                            c5 = txtc5.Text;

                            if (c5 != "ingresar")
                            {
                                labelre.Text = "TE EQUIVOCASTE DE FIESTA";
                            }
                            else
                            {
                                labelre.Text = "BIENVENIDO A LA FIESTA";
                            }
                        }
                    }
                }
            }
        }

        private void bvolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
