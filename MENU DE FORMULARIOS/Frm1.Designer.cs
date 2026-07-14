namespace MENU_DE_FORMULARIOS
{
    partial class Frm1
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txthoras = new TextBox();
            txttarifa = new TextBox();
            bcalcular = new Button();
            blimpiar = new Button();
            labelre = new Label();
            bvolver = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(135, 25);
            label1.Name = "label1";
            label1.Size = new Size(98, 30);
            label1.TabIndex = 0;
            label1.Text = "SALARIO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(22, 97);
            label2.Name = "label2";
            label2.Size = new Size(151, 18);
            label2.TabIndex = 1;
            label2.Text = "Horas trabajadas:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(42, 131);
            label3.Name = "label3";
            label3.Size = new Size(131, 18);
            label3.TabIndex = 2;
            label3.Text = "Tarifa por hora:";
            // 
            // txthoras
            // 
            txthoras.Location = new Point(194, 97);
            txthoras.Name = "txthoras";
            txthoras.Size = new Size(160, 23);
            txthoras.TabIndex = 3;
            // 
            // txttarifa
            // 
            txttarifa.Location = new Point(194, 131);
            txttarifa.Name = "txttarifa";
            txttarifa.Size = new Size(160, 23);
            txttarifa.TabIndex = 4;
            // 
            // bcalcular
            // 
            bcalcular.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bcalcular.Location = new Point(71, 189);
            bcalcular.Name = "bcalcular";
            bcalcular.Size = new Size(102, 39);
            bcalcular.TabIndex = 5;
            bcalcular.Text = "calcular";
            bcalcular.UseVisualStyleBackColor = true;
            bcalcular.Click += button1_Click;
            // 
            // blimpiar
            // 
            blimpiar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            blimpiar.Location = new Point(216, 189);
            blimpiar.Name = "blimpiar";
            blimpiar.Size = new Size(102, 39);
            blimpiar.TabIndex = 6;
            blimpiar.Text = "limpiar";
            blimpiar.UseVisualStyleBackColor = true;
            blimpiar.Click += button2_Click;
            // 
            // labelre
            // 
            labelre.AutoSize = true;
            labelre.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelre.Location = new Point(64, 258);
            labelre.Name = "labelre";
            labelre.Size = new Size(109, 18);
            labelre.TabIndex = 7;
            labelre.Text = "El salario es:";
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(164, 293);
            bvolver.Name = "bvolver";
            bvolver.Size = new Size(78, 29);
            bvolver.TabIndex = 8;
            bvolver.Text = "volver";
            bvolver.UseVisualStyleBackColor = true;
            bvolver.Click += bvolver_Click;
            // 
            // Frm1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(414, 346);
            Controls.Add(bvolver);
            Controls.Add(labelre);
            Controls.Add(blimpiar);
            Controls.Add(bcalcular);
            Controls.Add(txttarifa);
            Controls.Add(txthoras);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Frm1";
            Text = "Ejercicio 1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txthoras;
        private TextBox txttarifa;
        private Button bcalcular;
        private Button blimpiar;
        private Label labelre;
        private Button bvolver;
    }
}