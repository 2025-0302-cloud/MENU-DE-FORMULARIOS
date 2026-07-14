namespace MENU_DE_FORMULARIOS
{
    partial class Frm29
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelaje = new Label();
            labelvol = new Label();
            labelbas = new Label();
            txtdepo = new TextBox();
            label2 = new Label();
            label1 = new Label();
            labelalum = new Label();
            labelfut = new Label();
            bvolver = new Button();
            bagregar = new Button();
            SuspendLayout();
            // 
            // labelaje
            // 
            labelaje.AutoSize = true;
            labelaje.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelaje.Location = new Point(179, 366);
            labelaje.Name = "labelaje";
            labelaje.Size = new Size(13, 18);
            labelaje.TabIndex = 101;
            labelaje.Text = ".";
            // 
            // labelvol
            // 
            labelvol.AutoSize = true;
            labelvol.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelvol.Location = new Point(179, 326);
            labelvol.Name = "labelvol";
            labelvol.Size = new Size(13, 18);
            labelvol.TabIndex = 100;
            labelvol.Text = ".";
            // 
            // labelbas
            // 
            labelbas.AutoSize = true;
            labelbas.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelbas.Location = new Point(179, 293);
            labelbas.Name = "labelbas";
            labelbas.Size = new Size(13, 18);
            labelbas.TabIndex = 99;
            labelbas.Text = ".";
            // 
            // txtdepo
            // 
            txtdepo.Location = new Point(285, 117);
            txtdepo.Name = "txtdepo";
            txtdepo.Size = new Size(129, 23);
            txtdepo.TabIndex = 94;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(19, 117);
            label2.Name = "label2";
            label2.Size = new Size(249, 18);
            label2.TabIndex = 93;
            label2.Text = "Ingrese el deporte del alumno:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(39, 24);
            label1.Name = "label1";
            label1.Size = new Size(360, 36);
            label1.TabIndex = 92;
            label1.Text = "LOS DEPORTES A INGRESAR PUEDEN SER \r\nFUTBOL, BASQUET, VOLEY Y AJEDREZ.";
            // 
            // labelalum
            // 
            labelalum.AutoSize = true;
            labelalum.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelalum.Location = new Point(179, 81);
            labelalum.Name = "labelalum";
            labelalum.Size = new Size(103, 18);
            labelalum.TabIndex = 90;
            labelalum.Text = "Alumno N: 1";
            // 
            // labelfut
            // 
            labelfut.AutoSize = true;
            labelfut.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelfut.Location = new Point(179, 259);
            labelfut.Name = "labelfut";
            labelfut.Size = new Size(13, 18);
            labelfut.TabIndex = 88;
            labelfut.Text = ".";
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(179, 434);
            bvolver.Name = "bvolver";
            bvolver.Size = new Size(102, 38);
            bvolver.TabIndex = 87;
            bvolver.Text = "volver";
            bvolver.UseVisualStyleBackColor = true;
            bvolver.Click += bvolver_Click;
            // 
            // bagregar
            // 
            bagregar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bagregar.Location = new Point(179, 176);
            bagregar.Name = "bagregar";
            bagregar.Size = new Size(102, 39);
            bagregar.TabIndex = 86;
            bagregar.Text = "Agregar";
            bagregar.UseVisualStyleBackColor = true;
            bagregar.Click += bagregar_Click;
            // 
            // Frm29
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(464, 513);
            Controls.Add(labelaje);
            Controls.Add(labelvol);
            Controls.Add(labelbas);
            Controls.Add(txtdepo);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(labelalum);
            Controls.Add(labelfut);
            Controls.Add(bvolver);
            Controls.Add(bagregar);
            Name = "Frm29";
            Text = "ejercicio 29";
            Load += Frm29_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelaje;
        private Label labelvol;
        private Label labelbas;
        private TextBox txtdepo;
        private Label label2;
        private Label label1;
        private Label labelalum;
        private Label labelfut;
        private Button bvolver;
        private Button bagregar;
    }
}