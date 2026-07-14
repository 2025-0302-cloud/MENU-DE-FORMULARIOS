namespace MENU_DE_FORMULARIOS
{
    partial class Frm20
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
            labelraiz = new Label();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            blimpiar = new Button();
            labelpro = new Label();
            txtnum = new TextBox();
            labelcubo = new Label();
            bvolver = new Button();
            bcalcular = new Button();
            SuspendLayout();
            // 
            // labelraiz
            // 
            labelraiz.AutoSize = true;
            labelraiz.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelraiz.Location = new Point(270, 226);
            labelraiz.Name = "labelraiz";
            labelraiz.Size = new Size(13, 18);
            labelraiz.TabIndex = 99;
            labelraiz.Text = ".";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(116, 226);
            label4.Name = "label4";
            label4.Size = new Size(128, 18);
            label4.TabIndex = 96;
            label4.Text = "Raiz cuadrada:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(189, 192);
            label3.Name = "label3";
            label3.Size = new Size(55, 18);
            label3.TabIndex = 95;
            label3.Text = "Cubo:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(63, 70);
            label1.Name = "label1";
            label1.Size = new Size(167, 18);
            label1.TabIndex = 92;
            label1.Text = "Ingrese un numero: ";
            // 
            // blimpiar
            // 
            blimpiar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            blimpiar.Location = new Point(253, 119);
            blimpiar.Name = "blimpiar";
            blimpiar.Size = new Size(102, 39);
            blimpiar.TabIndex = 91;
            blimpiar.Text = "limpiar";
            blimpiar.UseVisualStyleBackColor = true;
            blimpiar.Click += blimpiar_Click;
            // 
            // labelpro
            // 
            labelpro.AutoSize = true;
            labelpro.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelpro.Location = new Point(189, 30);
            labelpro.Name = "labelpro";
            labelpro.Size = new Size(126, 18);
            labelpro.TabIndex = 90;
            labelpro.Text = "PROCESO N 1:";
            // 
            // txtnum
            // 
            txtnum.Location = new Point(253, 70);
            txtnum.Name = "txtnum";
            txtnum.Size = new Size(129, 23);
            txtnum.TabIndex = 89;
            // 
            // labelcubo
            // 
            labelcubo.AutoSize = true;
            labelcubo.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelcubo.Location = new Point(270, 192);
            labelcubo.Name = "labelcubo";
            labelcubo.Size = new Size(13, 18);
            labelcubo.TabIndex = 88;
            labelcubo.Text = ".";
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(189, 285);
            bvolver.Name = "bvolver";
            bvolver.Size = new Size(102, 38);
            bvolver.TabIndex = 87;
            bvolver.Text = "volver";
            bvolver.UseVisualStyleBackColor = true;
            bvolver.Click += bvolver_Click;
            // 
            // bcalcular
            // 
            bcalcular.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bcalcular.Location = new Point(128, 119);
            bcalcular.Name = "bcalcular";
            bcalcular.Size = new Size(102, 39);
            bcalcular.TabIndex = 86;
            bcalcular.Text = "Calcular";
            bcalcular.UseVisualStyleBackColor = true;
            bcalcular.Click += bcalcular_Click;
            // 
            // Frm20
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(467, 375);
            Controls.Add(labelraiz);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(blimpiar);
            Controls.Add(labelpro);
            Controls.Add(txtnum);
            Controls.Add(labelcubo);
            Controls.Add(bvolver);
            Controls.Add(bcalcular);
            Name = "Frm20";
            Text = "ejercicio 20";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labeldivi;
        private Label labelmulti;
        private Label labelresta;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox txtnum2;
        private Label label2;
        private Label label1;
        private Button blimpiar;
        private Label labelpro;
        private TextBox txtnum;
        private Label labelcubo;
        private Button bvolver;
        private Button bcalcular;
        private Label labelraiz;
    }
}