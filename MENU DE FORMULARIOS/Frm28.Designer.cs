namespace MENU_DE_FORMULARIOS
{
    partial class Frm28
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
            labelre2 = new Label();
            txtnum2 = new TextBox();
            label2 = new Label();
            label1 = new Label();
            blimpiar = new Button();
            txtnum = new TextBox();
            labelre = new Label();
            bvolver = new Button();
            bcalcular = new Button();
            SuspendLayout();
            // 
            // labelre2
            // 
            labelre2.AutoSize = true;
            labelre2.Font = new Font("Arial Rounded MT Bold", 14.25F);
            labelre2.Location = new Point(189, 243);
            labelre2.Name = "labelre2";
            labelre2.Size = new Size(16, 22);
            labelre2.TabIndex = 99;
            labelre2.Text = ".";
            // 
            // txtnum2
            // 
            txtnum2.Location = new Point(259, 72);
            txtnum2.Name = "txtnum2";
            txtnum2.Size = new Size(129, 23);
            txtnum2.TabIndex = 94;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(57, 72);
            label2.Name = "label2";
            label2.Size = new Size(187, 18);
            label2.TabIndex = 93;
            label2.Text = "Ingrese segunda nota:\r\n";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(64, 30);
            label1.Name = "label1";
            label1.Size = new Size(180, 18);
            label1.TabIndex = 92;
            label1.Text = "Ingrese primera nota:";
            // 
            // blimpiar
            // 
            blimpiar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            blimpiar.Location = new Point(245, 128);
            blimpiar.Name = "blimpiar";
            blimpiar.Size = new Size(102, 39);
            blimpiar.TabIndex = 91;
            blimpiar.Text = "limpiar";
            blimpiar.UseVisualStyleBackColor = true;
            blimpiar.Click += blimpiar_Click;
            // 
            // txtnum
            // 
            txtnum.Location = new Point(259, 30);
            txtnum.Name = "txtnum";
            txtnum.Size = new Size(129, 23);
            txtnum.TabIndex = 89;
            // 
            // labelre
            // 
            labelre.AutoSize = true;
            labelre.Font = new Font("Arial Rounded MT Bold", 14.25F);
            labelre.Location = new Point(171, 217);
            labelre.Name = "labelre";
            labelre.Size = new Size(16, 22);
            labelre.TabIndex = 88;
            labelre.Text = ".";
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(189, 299);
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
            bcalcular.Location = new Point(124, 128);
            bcalcular.Name = "bcalcular";
            bcalcular.Size = new Size(102, 39);
            bcalcular.TabIndex = 86;
            bcalcular.Text = "Calcular";
            bcalcular.UseVisualStyleBackColor = true;
            bcalcular.Click += bcalcular_Click;
            // 
            // Frm28
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(462, 393);
            Controls.Add(labelre2);
            Controls.Add(txtnum2);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(blimpiar);
            Controls.Add(txtnum);
            Controls.Add(labelre);
            Controls.Add(bvolver);
            Controls.Add(bcalcular);
            Name = "Frm28";
            Text = "ejercicio 28";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelre2;
        private TextBox txtnum2;
        private Label label2;
        private Label label1;
        private Button blimpiar;
        private TextBox txtnum;
        private Label labelre;
        private Button bvolver;
        private Button bcalcular;
    }
}