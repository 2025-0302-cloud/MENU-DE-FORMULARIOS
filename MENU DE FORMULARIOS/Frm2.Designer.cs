namespace MENU_DE_FORMULARIOS
{
    partial class Frm2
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
            label2 = new Label();
            txtsueldo = new TextBox();
            bcalcular = new Button();
            blimpiar = new Button();
            labeldes = new Label();
            bvolver = new Button();
            labelsueldo = new Label();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(37, 42);
            label2.Name = "label2";
            label2.Size = new Size(149, 18);
            label2.TabIndex = 2;
            label2.Text = "Ingrese el sueldo:";
            // 
            // txtsueldo
            // 
            txtsueldo.Location = new Point(208, 42);
            txtsueldo.Name = "txtsueldo";
            txtsueldo.Size = new Size(160, 23);
            txtsueldo.TabIndex = 4;
            // 
            // bcalcular
            // 
            bcalcular.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bcalcular.Location = new Point(84, 107);
            bcalcular.Name = "bcalcular";
            bcalcular.Size = new Size(102, 39);
            bcalcular.TabIndex = 6;
            bcalcular.Text = "calcular";
            bcalcular.UseVisualStyleBackColor = true;
            bcalcular.Click += bcalcular_Click;
            // 
            // blimpiar
            // 
            blimpiar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            blimpiar.Location = new Point(208, 107);
            blimpiar.Name = "blimpiar";
            blimpiar.Size = new Size(102, 39);
            blimpiar.TabIndex = 7;
            blimpiar.Text = "limpiar";
            blimpiar.UseVisualStyleBackColor = true;
            blimpiar.Click += blimpiar_Click;
            // 
            // labeldes
            // 
            labeldes.AutoSize = true;
            labeldes.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labeldes.Location = new Point(46, 185);
            labeldes.Name = "labeldes";
            labeldes.Size = new Size(13, 18);
            labeldes.TabIndex = 8;
            labeldes.Text = ".";
            labeldes.Click += labelre_Click;
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(157, 268);
            bvolver.Name = "bvolver";
            bvolver.Size = new Size(78, 29);
            bvolver.TabIndex = 10;
            bvolver.Text = "volver";
            bvolver.UseVisualStyleBackColor = true;
            bvolver.Click += bvolver_Click;
            // 
            // labelsueldo
            // 
            labelsueldo.AutoSize = true;
            labelsueldo.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelsueldo.Location = new Point(46, 222);
            labelsueldo.Name = "labelsueldo";
            labelsueldo.Size = new Size(13, 18);
            labelsueldo.TabIndex = 11;
            labelsueldo.Text = ".";
            // 
            // Frm2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(424, 318);
            Controls.Add(labelsueldo);
            Controls.Add(bvolver);
            Controls.Add(labeldes);
            Controls.Add(blimpiar);
            Controls.Add(bcalcular);
            Controls.Add(txtsueldo);
            Controls.Add(label2);
            Name = "Frm2";
            Text = "ejercicio 2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private TextBox txtsueldo;
        private Button bcalcular;
        private Button blimpiar;
        private Label labeldes;
        private Button bvolver;
        private Label labelsueldo;
    }
}