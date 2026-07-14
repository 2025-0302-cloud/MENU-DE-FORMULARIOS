namespace MENU_DE_FORMULARIOS
{
    partial class Frm5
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
            labelhoras = new Label();
            bvolver = new Button();
            labeldias = new Label();
            blimpiar = new Button();
            bcalcular = new Button();
            txttiempo = new TextBox();
            labeltiempo = new Label();
            labelminutos = new Label();
            SuspendLayout();
            // 
            // labelhoras
            // 
            labelhoras.AutoSize = true;
            labelhoras.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelhoras.Location = new Point(147, 226);
            labelhoras.Name = "labelhoras";
            labelhoras.Size = new Size(56, 18);
            labelhoras.TabIndex = 18;
            labelhoras.Text = "Horas";
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(175, 328);
            bvolver.Name = "bvolver";
            bvolver.Size = new Size(78, 29);
            bvolver.TabIndex = 17;
            bvolver.Text = "volver";
            bvolver.UseVisualStyleBackColor = true;
            bvolver.Click += bvolver_Click;
            // 
            // labeldias
            // 
            labeldias.AutoSize = true;
            labeldias.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labeldias.Location = new Point(147, 189);
            labeldias.Name = "labeldias";
            labeldias.Size = new Size(43, 18);
            labeldias.TabIndex = 16;
            labeldias.Text = "Dias";
            // 
            // blimpiar
            // 
            blimpiar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            blimpiar.Location = new Point(225, 100);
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
            bcalcular.Location = new Point(101, 100);
            bcalcular.Name = "bcalcular";
            bcalcular.Size = new Size(102, 39);
            bcalcular.TabIndex = 14;
            bcalcular.Text = "calcular";
            bcalcular.UseVisualStyleBackColor = true;
            bcalcular.Click += bcalcular_Click;
            // 
            // txttiempo
            // 
            txttiempo.Location = new Point(225, 35);
            txttiempo.Name = "txttiempo";
            txttiempo.Size = new Size(160, 23);
            txttiempo.TabIndex = 13;
            // 
            // labeltiempo
            // 
            labeltiempo.AutoSize = true;
            labeltiempo.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labeltiempo.Location = new Point(54, 35);
            labeltiempo.Name = "labeltiempo";
            labeltiempo.Size = new Size(162, 18);
            labeltiempo.TabIndex = 12;
            labeltiempo.Text = "Tiempo en minutos:";
            // 
            // labelminutos
            // 
            labelminutos.AutoSize = true;
            labelminutos.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelminutos.Location = new Point(147, 262);
            labelminutos.Name = "labelminutos";
            labelminutos.Size = new Size(70, 18);
            labelminutos.TabIndex = 19;
            labelminutos.Text = "Minutos";
            // 
            // Frm5
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(444, 394);
            Controls.Add(labelminutos);
            Controls.Add(labelhoras);
            Controls.Add(bvolver);
            Controls.Add(labeldias);
            Controls.Add(blimpiar);
            Controls.Add(bcalcular);
            Controls.Add(txttiempo);
            Controls.Add(labeltiempo);
            Name = "Frm5";
            Text = "ejercicio 5";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelhoras;
        private Button bvolver;
        private Label labeldias;
        private Button blimpiar;
        private Button bcalcular;
        private TextBox txttiempo;
        private Label labeltiempo;
        private Label labelminutos;
    }
}