namespace MENU_DE_FORMULARIOS
{
    public partial class menu : Form
    {
        public menu()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 1; i <= 30; i++)
            {
                listBox1.Items.Add("Ejercicio " + i);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor, seleccione un ejercicio de la lista.");
                return;
            }

            switch (listBox1.SelectedIndex + 1)
            {
                case 1:
                    Frm1 frm = new Frm1();
                    frm.ShowDialog();
                    break;

                case 2:
                    Frm2 frm2 = new Frm2();
                    frm2.ShowDialog();
                    break;

                case 3:
                    Frm3 frm3 = new Frm3();
                    frm3.ShowDialog();
                    break;

                case 4:
                    Frm4 frm4 = new Frm4();
                    frm4.ShowDialog();
                    break;

                case 5:
                    Frm5 frm5 = new Frm5();
                    frm5.ShowDialog();
                    break;

                case 6:
                    Frm6 frm6 = new Frm6();
                    frm6.ShowDialog();
                    break;

                case 7:
                    Frm7 frm7 = new Frm7();
                    frm7.ShowDialog();
                    break;

                case 8:
                    Frm8 frm8 = new Frm8();
                    frm8.ShowDialog();
                    break;

                case 9:
                    Frm9 frm9 = new Frm9();
                    frm9.ShowDialog();
                    break;

                case 10:
                    Frm10 frm10 = new Frm10();
                    frm10.ShowDialog();
                    break;

                case 11:
                    Frm11 frm11 = new Frm11();
                    frm11.ShowDialog();
                    break;

                case 12:
                    Frm12 frm12 = new Frm12();
                    frm12.ShowDialog();
                    break;

                case 13:
                    Frm13 frm13 = new Frm13();
                    frm13.ShowDialog();
                    break;

                case 14:
                    Frm14 frm14 = new Frm14();
                    frm14.ShowDialog();
                    break;

                case 15:
                    Frm15 frm15 = new Frm15();
                    frm15.ShowDialog();
                    break;

                case 16:
                    Frm16 frm16 = new Frm16();
                    frm16.ShowDialog();
                    break;

                case 17:
                    Frm17 frm17 = new Frm17();
                    frm17.ShowDialog();
                    break;

                case 18:
                    Frm18 frm18 = new Frm18();
                    frm18.ShowDialog();
                    break;

                case 19:
                    Frm19 frm19 = new Frm19();
                    frm19.ShowDialog();
                    break;

                case 20:
                    Frm20 frm20 = new Frm20();
                    frm20.ShowDialog();
                    break;

                case 21:
                    Frm21 frm21 = new Frm21();
                    frm21.ShowDialog();
                    break;

                case 22:
                    Frm22 frm22 = new Frm22();
                    frm22.ShowDialog();
                    break;

                case 23:
                    Frm23 frm23 = new Frm23();
                    frm23.ShowDialog();
                    break;

                case 24:
                    Frm24 frm24 = new Frm24();
                    frm24.ShowDialog();
                    break;

                case 25:
                    Frm25 frm25 = new Frm25();
                    frm25.ShowDialog();
                    break;

                case 26:
                    Frm26 frm26 = new Frm26();
                    frm26.ShowDialog();
                    break;

                case 27:
                    Frm27 frm27 = new Frm27();
                    frm27.ShowDialog();
                    break;

                case 28:
                    Frm28 frm28 = new Frm28();
                    frm28.ShowDialog();
                    break;

                case 29:
                    Frm29 frm29 = new Frm29();
                    frm29.ShowDialog();
                    break;

                case 30:
                    Frm30 frm30 = new Frm30();
                    frm30.ShowDialog();
                    break;
            }
        }
    }
}