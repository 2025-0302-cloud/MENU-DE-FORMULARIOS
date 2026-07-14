namespace MENU_DE_FORMULARIOS
{
    partial class Frm22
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
            txtladob = new TextBox();
            label2 = new Label();
            label1 = new Label();
            blimpiar = new Button();
            txtladoa = new TextBox();
            labelre = new Label();
            bvolver = new Button();
            bcalcular = new Button();
            label7 = new Label();
            txtladoc = new TextBox();
            SuspendLayout();
            // 
            // txtladob
            // 
            txtladob.Location = new Point(218, 77);
            txtladob.Name = "txtladob";
            txtladob.Size = new Size(129, 23);
            txtladob.TabIndex = 110;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(59, 77);
            label2.Name = "label2";
            label2.Size = new Size(126, 18);
            label2.TabIndex = 109;
            label2.Text = "Ingrese lado b:\r\n";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(59, 38);
            label1.Name = "label1";
            label1.Size = new Size(126, 18);
            label1.TabIndex = 108;
            label1.Text = "Ingrese lado a:";
            // 
            // blimpiar
            // 
            blimpiar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            blimpiar.Location = new Point(218, 169);
            blimpiar.Name = "blimpiar";
            blimpiar.Size = new Size(102, 39);
            blimpiar.TabIndex = 107;
            blimpiar.Text = "limpiar";
            blimpiar.UseVisualStyleBackColor = true;
            blimpiar.Click += blimpiar_Click;
            // 
            // txtladoa
            // 
            txtladoa.Location = new Point(218, 38);
            txtladoa.Name = "txtladoa";
            txtladoa.Size = new Size(129, 23);
            txtladoa.TabIndex = 105;
            // 
            // labelre
            // 
            labelre.AutoSize = true;
            labelre.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelre.Location = new Point(115, 245);
            labelre.Name = "labelre";
            labelre.Size = new Size(13, 18);
            labelre.TabIndex = 104;
            labelre.Text = ".";
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(144, 314);
            bvolver.Name = "bvolver";
            bvolver.Size = new Size(102, 38);
            bvolver.TabIndex = 103;
            bvolver.Text = "volver";
            bvolver.UseVisualStyleBackColor = true;
            bvolver.Click += bvolver_Click;
            // 
            // bcalcular
            // 
            bcalcular.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bcalcular.Location = new Point(97, 169);
            bcalcular.Name = "bcalcular";
            bcalcular.Size = new Size(102, 39);
            bcalcular.TabIndex = 102;
            bcalcular.Text = "Calcular";
            bcalcular.UseVisualStyleBackColor = true;
            bcalcular.Click += bcalcular_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(59, 115);
            label7.Name = "label7";
            label7.Size = new Size(126, 18);
            label7.TabIndex = 118;
            label7.Text = "Ingrese lado c:";
            // 
            // txtladoc
            // 
            txtladoc.Location = new Point(218, 115);
            txtladoc.Name = "txtladoc";
            txtladoc.Size = new Size(129, 23);
            txtladoc.TabIndex = 119;
            // 
            // Frm22
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(416, 396);
            Controls.Add(txtladoc);
            Controls.Add(label7);
            Controls.Add(txtladob);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(blimpiar);
            Controls.Add(txtladoa);
            Controls.Add(labelre);
            Controls.Add(bvolver);
            Controls.Add(bcalcular);
            Name = "Frm22";
            Text = "ejercicio 22";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtladob;
        private Label label2;
        private Label label1;
        private Button blimpiar;
        private TextBox txtladoa;
        private Label labelre;
        private Button bvolver;
        private Button bcalcular;
        private Label label7;
        private TextBox txtladoc;
    }
}