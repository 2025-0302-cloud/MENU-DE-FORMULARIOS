namespace MENU_DE_FORMULARIOS
{
    partial class Frm18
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
            blimpiar = new Button();
            labelcoe = new Label();
            txtcoea = new TextBox();
            labelre = new Label();
            bvolver = new Button();
            bcalcular = new Button();
            txtcoeb = new TextBox();
            txtcoec = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // blimpiar
            // 
            blimpiar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            blimpiar.Location = new Point(278, 249);
            blimpiar.Name = "blimpiar";
            blimpiar.Size = new Size(102, 39);
            blimpiar.TabIndex = 75;
            blimpiar.Text = "limpiar";
            blimpiar.UseVisualStyleBackColor = true;
            blimpiar.Click += blimpiar_Click;
            // 
            // labelcoe
            // 
            labelcoe.AutoSize = true;
            labelcoe.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelcoe.Location = new Point(23, 34);
            labelcoe.Name = "labelcoe";
            labelcoe.Size = new Size(517, 36);
            labelcoe.TabIndex = 74;
            labelcoe.Text = "Dada la ecuacion aX2 + bx + c = 0 ingresar los coeficientes a,b,c \r\npara calcular las posibles valores de X:";
            labelcoe.TextAlign = ContentAlignment.TopCenter;
            // 
            // txtcoea
            // 
            txtcoea.Location = new Point(278, 108);
            txtcoea.Name = "txtcoea";
            txtcoea.Size = new Size(129, 23);
            txtcoea.TabIndex = 73;
            // 
            // labelre
            // 
            labelre.AutoSize = true;
            labelre.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelre.Location = new Point(174, 327);
            labelre.Name = "labelre";
            labelre.Size = new Size(16, 22);
            labelre.TabIndex = 72;
            labelre.Text = ".";
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(221, 440);
            bvolver.Name = "bvolver";
            bvolver.Size = new Size(102, 38);
            bvolver.TabIndex = 71;
            bvolver.Text = "volver";
            bvolver.UseVisualStyleBackColor = true;
            bvolver.Click += bvolver_Click;
            // 
            // bcalcular
            // 
            bcalcular.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bcalcular.Location = new Point(158, 249);
            bcalcular.Name = "bcalcular";
            bcalcular.Size = new Size(102, 39);
            bcalcular.TabIndex = 70;
            bcalcular.Text = "Calcular";
            bcalcular.UseVisualStyleBackColor = true;
            bcalcular.Click += bcalcular_Click;
            // 
            // txtcoeb
            // 
            txtcoeb.Location = new Point(278, 145);
            txtcoeb.Name = "txtcoeb";
            txtcoeb.Size = new Size(129, 23);
            txtcoeb.TabIndex = 76;
            // 
            // txtcoec
            // 
            txtcoec.Location = new Point(278, 184);
            txtcoec.Name = "txtcoec";
            txtcoec.Size = new Size(129, 23);
            txtcoec.TabIndex = 77;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(129, 108);
            label1.Name = "label1";
            label1.Size = new Size(118, 18);
            label1.TabIndex = 78;
            label1.Text = "Coeficiente a:\r\n";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(129, 145);
            label2.Name = "label2";
            label2.Size = new Size(118, 18);
            label2.TabIndex = 79;
            label2.Text = "Coeficiente b:\r\n";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(129, 184);
            label3.Name = "label3";
            label3.Size = new Size(118, 18);
            label3.TabIndex = 80;
            label3.Text = "Coeficiente c:\r\n";
            label3.TextAlign = ContentAlignment.TopCenter;
            // 
            // Frm18
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(593, 540);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtcoec);
            Controls.Add(txtcoeb);
            Controls.Add(blimpiar);
            Controls.Add(labelcoe);
            Controls.Add(txtcoea);
            Controls.Add(labelre);
            Controls.Add(bvolver);
            Controls.Add(bcalcular);
            Name = "Frm18";
            Text = "ejercicio 18";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button blimpiar;
        private Label labelcoe;
        private TextBox txtcoea;
        private Label labelre;
        private Button bvolver;
        private Button bcalcular;
        private TextBox txtcoeb;
        private TextBox txtcoec;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}