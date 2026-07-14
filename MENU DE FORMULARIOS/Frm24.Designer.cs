namespace MENU_DE_FORMULARIOS
{
    partial class Frm24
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
            labelvol = new Label();
            labelarea = new Label();
            label1 = new Label();
            blimpiar = new Button();
            txtnum = new TextBox();
            labellon = new Label();
            bvolver = new Button();
            bcalcular = new Button();
            SuspendLayout();
            // 
            // labelvol
            // 
            labelvol.AutoSize = true;
            labelvol.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelvol.Location = new Point(118, 234);
            labelvol.Name = "labelvol";
            labelvol.Size = new Size(13, 18);
            labelvol.TabIndex = 100;
            labelvol.Text = ".";
            // 
            // labelarea
            // 
            labelarea.AutoSize = true;
            labelarea.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelarea.Location = new Point(118, 199);
            labelarea.Name = "labelarea";
            labelarea.Size = new Size(13, 18);
            labelarea.TabIndex = 99;
            labelarea.Text = ".";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(41, 31);
            label1.Name = "label1";
            label1.Size = new Size(300, 18);
            label1.TabIndex = 92;
            label1.Text = "Ingrese el radio de la circunferencia:\r\n";
            // 
            // blimpiar
            // 
            blimpiar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            blimpiar.Location = new Point(241, 82);
            blimpiar.Name = "blimpiar";
            blimpiar.Size = new Size(102, 39);
            blimpiar.TabIndex = 91;
            blimpiar.Text = "limpiar";
            blimpiar.UseVisualStyleBackColor = true;
            blimpiar.Click += blimpiar_Click;
            // 
            // txtnum
            // 
            txtnum.Location = new Point(347, 31);
            txtnum.Name = "txtnum";
            txtnum.Size = new Size(67, 23);
            txtnum.TabIndex = 89;
            // 
            // labellon
            // 
            labellon.AutoSize = true;
            labellon.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labellon.Location = new Point(118, 162);
            labellon.Name = "labellon";
            labellon.Size = new Size(13, 18);
            labellon.TabIndex = 88;
            labellon.Text = ".";
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(161, 287);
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
            bcalcular.Location = new Point(118, 82);
            bcalcular.Name = "bcalcular";
            bcalcular.Size = new Size(102, 39);
            bcalcular.TabIndex = 86;
            bcalcular.Text = "Calcular";
            bcalcular.UseVisualStyleBackColor = true;
            bcalcular.Click += bcalcular_Click;
            // 
            // Frm24
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(479, 359);
            Controls.Add(labelvol);
            Controls.Add(labelarea);
            Controls.Add(label1);
            Controls.Add(blimpiar);
            Controls.Add(txtnum);
            Controls.Add(labellon);
            Controls.Add(bvolver);
            Controls.Add(bcalcular);
            Name = "Frm24";
            Text = "ejercicio 24";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelvol;
        private Label labelarea;
        private Label label1;
        private Button blimpiar;
        private TextBox txtnum;
        private Label labellon;
        private Button bvolver;
        private Button bcalcular;
    }
}