namespace MENU_DE_FORMULARIOS
{
    partial class Frm15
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
            labelnum = new Label();
            labelre = new Label();
            bvolver = new Button();
            bcalcular = new Button();
            labelre2 = new Label();
            SuspendLayout();
            // 
            // labelnum
            // 
            labelnum.AutoSize = true;
            labelnum.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelnum.Location = new Point(44, 44);
            labelnum.Name = "labelnum";
            labelnum.Size = new Size(288, 18);
            labelnum.TabIndex = 68;
            labelnum.Text = "Rango: numeros pares del 20 al 30.";
            // 
            // labelre
            // 
            labelre.AutoSize = true;
            labelre.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelre.Location = new Point(79, 166);
            labelre.Name = "labelre";
            labelre.Size = new Size(16, 22);
            labelre.TabIndex = 66;
            labelre.Text = ".";
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(121, 270);
            bvolver.Name = "bvolver";
            bvolver.Size = new Size(102, 38);
            bvolver.TabIndex = 65;
            bvolver.Text = "volver";
            bvolver.UseVisualStyleBackColor = true;
            bvolver.Click += bvolver_Click;
            // 
            // bcalcular
            // 
            bcalcular.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bcalcular.Location = new Point(121, 99);
            bcalcular.Name = "bcalcular";
            bcalcular.Size = new Size(102, 39);
            bcalcular.TabIndex = 64;
            bcalcular.Text = "Calcular";
            bcalcular.UseVisualStyleBackColor = true;
            bcalcular.Click += bcalcular_Click;
            // 
            // labelre2
            // 
            labelre2.AutoSize = true;
            labelre2.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelre2.Location = new Point(79, 215);
            labelre2.Name = "labelre2";
            labelre2.Size = new Size(16, 22);
            labelre2.TabIndex = 72;
            labelre2.Text = ".";
            // 
            // Frm15
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(368, 354);
            Controls.Add(labelre2);
            Controls.Add(labelnum);
            Controls.Add(labelre);
            Controls.Add(bvolver);
            Controls.Add(bcalcular);
            Name = "Frm15";
            Text = "ejercicio 15";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label labelnum;
        private Label labelre;
        private Button bvolver;
        private Button bcalcular;
        private Label labelre2;
    }
}