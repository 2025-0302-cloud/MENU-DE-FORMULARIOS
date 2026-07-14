namespace MENU_DE_FORMULARIOS
{
    partial class Frm10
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
            SuspendLayout();
            // 
            // blimpiar
            // 
            blimpiar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            blimpiar.Location = new Point(242, 87);
            blimpiar.Name = "blimpiar";
            blimpiar.Size = new Size(102, 39);
            blimpiar.TabIndex = 49;
            blimpiar.Text = "limpiar";
            blimpiar.UseVisualStyleBackColor = true;
            blimpiar.Click += blimpiar_Click;
            // 
            // labelnum
            // 
            labelnum.AutoSize = true;
            labelnum.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelnum.Location = new Point(54, 37);
            labelnum.Name = "labelnum";
            labelnum.Size = new Size(163, 18);
            labelnum.TabIndex = 47;
            labelnum.Text = "Ingrese un numero:";
            // 
            // txtnum
            // 
            txtnum.Location = new Point(230, 37);
            txtnum.Name = "txtnum";
            txtnum.Size = new Size(129, 23);
            txtnum.TabIndex = 45;
            // 
            // labelre
            // 
            labelre.AutoSize = true;
            labelre.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelre.Location = new Point(68, 171);
            labelre.Name = "labelre";
            labelre.Size = new Size(13, 18);
            labelre.TabIndex = 44;
            labelre.Text = ".";
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(139, 231);
            bvolver.Name = "bvolver";
            bvolver.Size = new Size(78, 29);
            bvolver.TabIndex = 43;
            bvolver.Text = "volver";
            bvolver.UseVisualStyleBackColor = true;
            bvolver.Click += bvolver_Click;
            // 
            // bcalcular
            // 
            bcalcular.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bcalcular.Location = new Point(115, 87);
            bcalcular.Name = "bcalcular";
            bcalcular.Size = new Size(102, 39);
            bcalcular.TabIndex = 42;
            bcalcular.Text = "Calcular";
            bcalcular.UseVisualStyleBackColor = true;
            bcalcular.Click += bcalcular_Click;
            // 
            // Frm10
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(427, 342);
            Controls.Add(blimpiar);
            Controls.Add(labelnum);
            Controls.Add(txtnum);
            Controls.Add(labelre);
            Controls.Add(bvolver);
            Controls.Add(bcalcular);
            Name = "Frm10";
            Text = "ejercicio 10";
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
    }
}