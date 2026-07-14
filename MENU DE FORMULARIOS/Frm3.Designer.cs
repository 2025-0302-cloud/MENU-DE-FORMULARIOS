namespace MENU_DE_FORMULARIOS
{
    partial class Frm3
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
            labelmonto = new Label();
            txtcompra = new TextBox();
            bcalcular = new Button();
            blimpiar = new Button();
            labelre = new Label();
            bvolver = new Button();
            SuspendLayout();
            // 
            // labelmonto
            // 
            labelmonto.AutoSize = true;
            labelmonto.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelmonto.Location = new Point(34, 56);
            labelmonto.Name = "labelmonto";
            labelmonto.Size = new Size(169, 18);
            labelmonto.TabIndex = 3;
            labelmonto.Text = "Monto de la compra:";
            // 
            // txtcompra
            // 
            txtcompra.Location = new Point(221, 56);
            txtcompra.Name = "txtcompra";
            txtcompra.Size = new Size(160, 23);
            txtcompra.TabIndex = 5;
            // 
            // bcalcular
            // 
            bcalcular.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bcalcular.Location = new Point(73, 120);
            bcalcular.Name = "bcalcular";
            bcalcular.Size = new Size(102, 39);
            bcalcular.TabIndex = 7;
            bcalcular.Text = "calcular";
            bcalcular.UseVisualStyleBackColor = true;
            bcalcular.Click += bcalcular_Click;
            // 
            // blimpiar
            // 
            blimpiar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            blimpiar.Location = new Point(212, 120);
            blimpiar.Name = "blimpiar";
            blimpiar.Size = new Size(102, 39);
            blimpiar.TabIndex = 8;
            blimpiar.Text = "limpiar";
            blimpiar.UseVisualStyleBackColor = true;
            blimpiar.Click += blimpiar_Click;
            // 
            // labelre
            // 
            labelre.AutoSize = true;
            labelre.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelre.Location = new Point(34, 204);
            labelre.Name = "labelre";
            labelre.Size = new Size(109, 18);
            labelre.TabIndex = 9;
            labelre.Text = "El salario es:";
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(147, 265);
            bvolver.Name = "bvolver";
            bvolver.Size = new Size(78, 29);
            bvolver.TabIndex = 11;
            bvolver.Text = "volver";
            bvolver.UseVisualStyleBackColor = true;
            bvolver.Click += bvolver_Click;
            // 
            // Frm3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(417, 337);
            Controls.Add(bvolver);
            Controls.Add(labelre);
            Controls.Add(blimpiar);
            Controls.Add(bcalcular);
            Controls.Add(txtcompra);
            Controls.Add(labelmonto);
            Name = "Frm3";
            Text = "ejercicio 3";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelmonto;
        private TextBox txtcompra;
        private Button bcalcular;
        private Button blimpiar;
        private Label labelre;
        private Button bvolver;
    }
}