namespace MENU_DE_FORMULARIOS
{
    partial class Frm6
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
            blimpiar = new Button();
            bcalcular = new Button();
            txtn = new TextBox();
            labeln = new Label();
            listboxn = new ListBox();
            labeln3 = new Label();
            SuspendLayout();
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(169, 489);
            bvolver.Name = "bvolver";
            bvolver.Size = new Size(78, 29);
            bvolver.TabIndex = 23;
            bvolver.Text = "volver";
            bvolver.UseVisualStyleBackColor = true;
            bvolver.Click += bvolver_Click;
            // 
            // blimpiar
            // 
            blimpiar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            blimpiar.Location = new Point(273, 135);
            blimpiar.Name = "blimpiar";
            blimpiar.Size = new Size(102, 39);
            blimpiar.TabIndex = 21;
            blimpiar.Text = "limpiar";
            blimpiar.UseVisualStyleBackColor = true;
            blimpiar.Click += blimpiar_Click;
            // 
            // bcalcular
            // 
            bcalcular.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bcalcular.Location = new Point(116, 135);
            bcalcular.Name = "bcalcular";
            bcalcular.Size = new Size(102, 39);
            bcalcular.TabIndex = 20;
            bcalcular.Text = "calcular";
            bcalcular.UseVisualStyleBackColor = true;
            bcalcular.Click += bcalcular_Click;
            // 
            // txtn
            // 
            txtn.Location = new Point(247, 71);
            txtn.Name = "txtn";
            txtn.Size = new Size(160, 23);
            txtn.TabIndex = 19;
            // 
            // labeln
            // 
            labeln.AutoSize = true;
            labeln.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labeln.Location = new Point(45, 71);
            labeln.Name = "labeln";
            labeln.Size = new Size(173, 36);
            labeln.TabIndex = 18;
            labeln.Text = "Ingrese el numero N:\r\n\r\n";
            // 
            // listboxn
            // 
            listboxn.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listboxn.FormattingEnabled = true;
            listboxn.Location = new Point(149, 229);
            listboxn.Name = "listboxn";
            listboxn.Size = new Size(152, 129);
            listboxn.TabIndex = 24;
            // 
            // labeln3
            // 
            labeln3.AutoSize = true;
            labeln3.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labeln3.Location = new Point(109, 396);
            labeln3.Name = "labeln3";
            labeln3.Size = new Size(13, 18);
            labeln3.TabIndex = 25;
            labeln3.Text = ".";
            labeln3.Click += labeln3_Click;
            // 
            // Frm6
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(461, 543);
            Controls.Add(labeln3);
            Controls.Add(listboxn);
            Controls.Add(bvolver);
            Controls.Add(blimpiar);
            Controls.Add(bcalcular);
            Controls.Add(txtn);
            Controls.Add(labeln);
            Name = "Frm6";
            Text = "ejercicio 6";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button bvolver;
        private Button blimpiar;
        private Button bcalcular;
        private TextBox txtn;
        private Label labeln;
        private ListBox listboxn;
        private Label labeln3;
    }
}