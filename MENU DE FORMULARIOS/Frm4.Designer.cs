namespace MENU_DE_FORMULARIOS
{
    partial class Frm4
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
            bvolver = new Button();
            labelre = new Label();
            blimpiar = new Button();
            bcalcular = new Button();
            txttiempo = new TextBox();
            labeltiempo = new Label();
            SuspendLayout();
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(245, 255);
            bvolver.Name = "bvolver";
            bvolver.Size = new Size(78, 29);
            bvolver.TabIndex = 17;
            bvolver.Text = "volver";
            bvolver.UseVisualStyleBackColor = true;
            bvolver.Click += bvolver_Click;
            // 
            // labelre
            // 
            labelre.AutoSize = true;
            labelre.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelre.Location = new Point(122, 198);
            labelre.Name = "labelre";
            labelre.Size = new Size(109, 18);
            labelre.TabIndex = 16;
            labelre.Text = "El salario es:";
            // 
            // blimpiar
            // 
            blimpiar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            blimpiar.Location = new Point(319, 116);
            blimpiar.Name = "blimpiar";
            blimpiar.Size = new Size(102, 39);
            blimpiar.TabIndex = 15;
            blimpiar.Text = "limpiar";
            blimpiar.UseVisualStyleBackColor = true;
            blimpiar.Click += blimpiar_Click;
            // 
            // bcalcular
            // 
            bcalcular.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bcalcular.Location = new Point(162, 116);
            bcalcular.Name = "bcalcular";
            bcalcular.Size = new Size(102, 39);
            bcalcular.TabIndex = 14;
            bcalcular.Text = "calcular";
            bcalcular.UseVisualStyleBackColor = true;
            bcalcular.Click += bcalcular_Click;
            // 
            // txttiempo
            // 
            txttiempo.Location = new Point(331, 52);
            txttiempo.Name = "txttiempo";
            txttiempo.Size = new Size(160, 23);
            txttiempo.TabIndex = 13;
            // 
            // labeltiempo
            // 
            labeltiempo.AutoSize = true;
            labeltiempo.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labeltiempo.Location = new Point(49, 52);
            labeltiempo.Name = "labeltiempo";
            labeltiempo.Size = new Size(256, 18);
            labeltiempo.TabIndex = 12;
            labeltiempo.Text = "Ingrese el tiempo en segundos:";
            // 
            // Frm4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(555, 337);
            Controls.Add(bvolver);
            Controls.Add(labelre);
            Controls.Add(blimpiar);
            Controls.Add(bcalcular);
            Controls.Add(txttiempo);
            Controls.Add(labeltiempo);
            Name = "Frm4";
            Text = "ejercicio 4";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button bvolver;
        private Label labelre;
        private Button blimpiar;
        private Button bcalcular;
        private TextBox txttiempo;
        private Label labeltiempo;
    }
}