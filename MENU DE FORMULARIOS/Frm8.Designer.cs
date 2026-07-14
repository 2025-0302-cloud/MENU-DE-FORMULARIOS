namespace MENU_DE_FORMULARIOS
{
    partial class Frm8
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
            label2 = new Label();
            label1 = new Label();
            txttarifa = new TextBox();
            txthoras = new TextBox();
            labelre = new Label();
            bvolver = new Button();
            bcalcular = new Button();
            SuspendLayout();
            // 
            // blimpiar
            // 
            blimpiar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            blimpiar.Location = new Point(233, 132);
            blimpiar.Name = "blimpiar";
            blimpiar.Size = new Size(102, 39);
            blimpiar.TabIndex = 41;
            blimpiar.Text = "limpiar";
            blimpiar.UseVisualStyleBackColor = true;
            blimpiar.Click += blimpiar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(77, 61);
            label2.Name = "label2";
            label2.Size = new Size(131, 18);
            label2.TabIndex = 40;
            label2.Text = "Tarifa por hora:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(57, 22);
            label1.Name = "label1";
            label1.Size = new Size(151, 18);
            label1.TabIndex = 39;
            label1.Text = "Horas trabajadas:";
            // 
            // txttarifa
            // 
            txttarifa.Location = new Point(233, 61);
            txttarifa.Name = "txttarifa";
            txttarifa.Size = new Size(129, 23);
            txttarifa.TabIndex = 38;
            // 
            // txthoras
            // 
            txthoras.Location = new Point(233, 22);
            txthoras.Name = "txthoras";
            txthoras.Size = new Size(129, 23);
            txthoras.TabIndex = 37;
            // 
            // labelre
            // 
            labelre.AutoSize = true;
            labelre.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelre.Location = new Point(57, 224);
            labelre.Name = "labelre";
            labelre.Size = new Size(13, 18);
            labelre.TabIndex = 36;
            labelre.Text = ".";
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(174, 293);
            bvolver.Name = "bvolver";
            bvolver.Size = new Size(78, 29);
            bvolver.TabIndex = 35;
            bvolver.Text = "volver";
            bvolver.UseVisualStyleBackColor = true;
            bvolver.Click += bvolver_Click;
            // 
            // bcalcular
            // 
            bcalcular.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bcalcular.Location = new Point(90, 132);
            bcalcular.Name = "bcalcular";
            bcalcular.Size = new Size(102, 39);
            bcalcular.TabIndex = 32;
            bcalcular.Text = "Calcular";
            bcalcular.UseVisualStyleBackColor = true;
            bcalcular.Click += bcalcular_Click;
            // 
            // Frm8
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(452, 357);
            Controls.Add(blimpiar);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txttarifa);
            Controls.Add(txthoras);
            Controls.Add(labelre);
            Controls.Add(bvolver);
            Controls.Add(bcalcular);
            Name = "Frm8";
            Text = "ejercicio 8";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button blimpiar;
        private Label label2;
        private Label label1;
        private TextBox txttarifa;
        private TextBox txthoras;
        private Label labelre;
        private Button bvolver;
        private Button bcalcular;
    }
}