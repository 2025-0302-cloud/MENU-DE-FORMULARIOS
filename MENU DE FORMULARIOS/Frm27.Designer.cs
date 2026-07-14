namespace MENU_DE_FORMULARIOS
{
    partial class Frm27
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
            labelegre = new Label();
            txtnum = new TextBox();
            labelre = new Label();
            bvolver = new Button();
            bagregar = new Button();
            SuspendLayout();
            // 
            // labelre2
            // 
            labelre2.AutoSize = true;
            labelre2.Font = new Font("Arial Rounded MT Bold", 12F);
            labelre2.Location = new Point(99, 213);
            labelre2.Name = "labelre2";
            labelre2.Size = new Size(13, 18);
            labelre2.TabIndex = 99;
            labelre2.Text = ".";
            // 
            // labelegre
            // 
            labelegre.AutoSize = true;
            labelegre.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelegre.Location = new Point(68, 31);
            labelegre.Name = "labelegre";
            labelegre.Size = new Size(152, 18);
            labelegre.TabIndex = 92;
            labelegre.Text = "Ingrese 1 egreso: ";
            // 
            // txtnum
            // 
            txtnum.Location = new Point(248, 31);
            txtnum.Name = "txtnum";
            txtnum.Size = new Size(129, 23);
            txtnum.TabIndex = 89;
            // 
            // labelre
            // 
            labelre.AutoSize = true;
            labelre.Font = new Font("Arial Rounded MT Bold", 12F);
            labelre.Location = new Point(99, 171);
            labelre.Name = "labelre";
            labelre.Size = new Size(13, 18);
            labelre.TabIndex = 88;
            labelre.Text = ".";
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(172, 260);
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
            bagregar.Location = new Point(172, 85);
            bagregar.Name = "bagregar";
            bagregar.Size = new Size(102, 39);
            bagregar.TabIndex = 86;
            bagregar.Text = "Agregar";
            bagregar.UseVisualStyleBackColor = true;
            bagregar.Click += bagregar_Click;
            // 
            // Frm27
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(459, 351);
            Controls.Add(labelre2);
            Controls.Add(labelegre);
            Controls.Add(txtnum);
            Controls.Add(labelre);
            Controls.Add(bvolver);
            Controls.Add(bagregar);
            Name = "Frm27";
            Text = "ejercicio 27";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labeldivi;
        private Label labelmulti;
        private Label labelresta;
        private Label label6;
        private Label label5;
        private TextBox txtnum2;
        private Label label2;
        private Label label1;
        private TextBox txtnum;
        private Label labelre;
        private Button bvolver;
        private Button bagregar;
        private Label labelegre;
        private Label labelre2;
    }
}