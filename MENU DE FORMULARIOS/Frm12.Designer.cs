namespace MENU_DE_FORMULARIOS
{
    partial class Frm12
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
            txtnum = new TextBox();
            labelnum = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            breiniciar = new Button();
            bagregar = new Button();
            labelposi = new Label();
            labelimpar = new Label();
            labelnega = new Label();
            bvolver = new Button();
            labelpar = new Label();
            SuspendLayout();
            // 
            // txtnum
            // 
            txtnum.Location = new Point(210, 19);
            txtnum.Name = "txtnum";
            txtnum.Size = new Size(129, 23);
            txtnum.TabIndex = 82;
            // 
            // labelnum
            // 
            labelnum.AutoSize = true;
            labelnum.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelnum.Location = new Point(33, 19);
            labelnum.Name = "labelnum";
            labelnum.Size = new Size(163, 18);
            labelnum.TabIndex = 81;
            labelnum.Text = "Ingrese un numero:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(100, 258);
            label4.Name = "label4";
            label4.Size = new Size(93, 18);
            label4.TabIndex = 79;
            label4.Text = "Negativos:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(111, 217);
            label3.Name = "label3";
            label3.Size = new Size(85, 18);
            label3.TabIndex = 78;
            label3.Text = "Positivos:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(118, 178);
            label2.Name = "label2";
            label2.Size = new Size(78, 18);
            label2.TabIndex = 77;
            label2.Text = "Impares:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(136, 140);
            label1.Name = "label1";
            label1.Size = new Size(60, 18);
            label1.TabIndex = 76;
            label1.Text = "Pares:";
            // 
            // breiniciar
            // 
            breiniciar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            breiniciar.Location = new Point(100, 312);
            breiniciar.Name = "breiniciar";
            breiniciar.Size = new Size(102, 39);
            breiniciar.TabIndex = 75;
            breiniciar.Text = "Reiniciar";
            breiniciar.UseVisualStyleBackColor = true;
            breiniciar.Click += breiniciar_Click;
            // 
            // bagregar
            // 
            bagregar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bagregar.Location = new Point(149, 65);
            bagregar.Name = "bagregar";
            bagregar.Size = new Size(102, 39);
            bagregar.TabIndex = 73;
            bagregar.Text = "Agregar";
            bagregar.UseVisualStyleBackColor = true;
            bagregar.Click += bagregar_Click;
            // 
            // labelposi
            // 
            labelposi.AutoSize = true;
            labelposi.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelposi.Location = new Point(233, 217);
            labelposi.Name = "labelposi";
            labelposi.Size = new Size(18, 18);
            labelposi.TabIndex = 72;
            labelposi.Text = "0";
            // 
            // labelimpar
            // 
            labelimpar.AutoSize = true;
            labelimpar.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelimpar.Location = new Point(233, 178);
            labelimpar.Name = "labelimpar";
            labelimpar.Size = new Size(18, 18);
            labelimpar.TabIndex = 71;
            labelimpar.Text = "0";
            // 
            // labelnega
            // 
            labelnega.AutoSize = true;
            labelnega.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelnega.Location = new Point(232, 258);
            labelnega.Name = "labelnega";
            labelnega.Size = new Size(18, 18);
            labelnega.TabIndex = 70;
            labelnega.Text = "0";
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(233, 314);
            bvolver.Name = "bvolver";
            bvolver.Size = new Size(78, 39);
            bvolver.TabIndex = 69;
            bvolver.Text = "volver";
            bvolver.UseVisualStyleBackColor = true;
            bvolver.Click += bvolver_Click;
            // 
            // labelpar
            // 
            labelpar.AutoSize = true;
            labelpar.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelpar.Location = new Point(233, 140);
            labelpar.Name = "labelpar";
            labelpar.Size = new Size(18, 18);
            labelpar.TabIndex = 68;
            labelpar.Text = "0";
            // 
            // Frm12
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(396, 386);
            Controls.Add(txtnum);
            Controls.Add(labelnum);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(breiniciar);
            Controls.Add(bagregar);
            Controls.Add(labelposi);
            Controls.Add(labelimpar);
            Controls.Add(labelnega);
            Controls.Add(bvolver);
            Controls.Add(labelpar);
            Name = "Frm12";
            Text = "ejercicio 12";
            Load += Frm12_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label6;
        private TextBox txtnum;
        private Label labelnum;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button breiniciar;
        private Label labeltotal;
        private Button bagregar;
        private Label labelpb;
        private Label labeliva;
        private Label labeldes;
        private Button bvolver;
        private Label labelpar;
        private Label labelnega;
        private Label labelimpar;
        private Label labelposi;
    }
}