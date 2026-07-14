namespace MENU_DE_FORMULARIOS
{
    partial class Frm23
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
            labelnum = new Label();
            txtnum = new TextBox();
            labelre = new Label();
            bvolver = new Button();
            bcalcular = new Button();
            label1 = new Label();
            txtnum2 = new TextBox();
            SuspendLayout();
            // 
            // blimpiar
            // 
            blimpiar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            blimpiar.Location = new Point(236, 160);
            blimpiar.Name = "blimpiar";
            blimpiar.Size = new Size(102, 39);
            blimpiar.TabIndex = 75;
            blimpiar.Text = "limpiar";
            blimpiar.UseVisualStyleBackColor = true;
            blimpiar.Click += blimpiar_Click;
            // 
            // labelnum
            // 
            labelnum.AutoSize = true;
            labelnum.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelnum.Location = new Point(46, 46);
            labelnum.Name = "labelnum";
            labelnum.Size = new Size(186, 18);
            labelnum.TabIndex = 74;
            labelnum.Text = "Ingrese primer cateto:";
            // 
            // txtnum
            // 
            txtnum.Location = new Point(261, 41);
            txtnum.Name = "txtnum";
            txtnum.Size = new Size(129, 23);
            txtnum.TabIndex = 73;
            // 
            // labelre
            // 
            labelre.AutoSize = true;
            labelre.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelre.Location = new Point(71, 244);
            labelre.Name = "labelre";
            labelre.Size = new Size(16, 22);
            labelre.TabIndex = 72;
            labelre.Text = ".";
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(148, 303);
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
            bcalcular.Location = new Point(102, 160);
            bcalcular.Name = "bcalcular";
            bcalcular.Size = new Size(102, 39);
            bcalcular.TabIndex = 70;
            bcalcular.Text = "Calcular";
            bcalcular.UseVisualStyleBackColor = true;
            bcalcular.Click += bcalcular_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(29, 96);
            label1.Name = "label1";
            label1.Size = new Size(203, 18);
            label1.TabIndex = 76;
            label1.Text = "Ingrese segundo cateto:";
            // 
            // txtnum2
            // 
            txtnum2.Location = new Point(261, 96);
            txtnum2.Name = "txtnum2";
            txtnum2.Size = new Size(129, 23);
            txtnum2.TabIndex = 77;
            // 
            // Frm23
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(433, 375);
            Controls.Add(txtnum2);
            Controls.Add(label1);
            Controls.Add(blimpiar);
            Controls.Add(labelnum);
            Controls.Add(txtnum);
            Controls.Add(labelre);
            Controls.Add(bvolver);
            Controls.Add(bcalcular);
            Name = "Frm23";
            Text = "ejercicio 23";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button blimpiar;
        private Label labelnum;
        private TextBox txtnum;
        private Label labelre;
        private Button bvolver;
        private Button bcalcular;
        private Label label1;
        private TextBox txtnum2;
    }
}