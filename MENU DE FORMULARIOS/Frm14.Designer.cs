namespace MENU_DE_FORMULARIOS
{
    partial class Frm14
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
            blimpiar = new Button();
            labelnum = new Label();
            txtnum = new TextBox();
            labelre = new Label();
            bvolver = new Button();
            bagregar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(199, 154);
            label1.Name = "label1";
            label1.Size = new Size(58, 18);
            label1.TabIndex = 63;
            label1.Text = "Suma:";
            // 
            // blimpiar
            // 
            blimpiar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            blimpiar.Location = new Point(236, 243);
            blimpiar.Name = "blimpiar";
            blimpiar.Size = new Size(102, 39);
            blimpiar.TabIndex = 62;
            blimpiar.Text = "limpiar";
            blimpiar.UseVisualStyleBackColor = true;
            blimpiar.Click += blimpiar_Click;
            // 
            // labelnum
            // 
            labelnum.AutoSize = true;
            labelnum.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelnum.Location = new Point(51, 34);
            labelnum.Name = "labelnum";
            labelnum.Size = new Size(163, 18);
            labelnum.TabIndex = 61;
            labelnum.Text = "Ingrese un numero:";
            // 
            // txtnum
            // 
            txtnum.Location = new Point(245, 34);
            txtnum.Name = "txtnum";
            txtnum.Size = new Size(129, 23);
            txtnum.TabIndex = 60;
            // 
            // labelre
            // 
            labelre.AutoSize = true;
            labelre.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelre.Location = new Point(198, 190);
            labelre.Name = "labelre";
            labelre.Size = new Size(16, 22);
            labelre.TabIndex = 59;
            labelre.Text = ".";
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(92, 243);
            bvolver.Name = "bvolver";
            bvolver.Size = new Size(102, 38);
            bvolver.TabIndex = 58;
            bvolver.Text = "volver";
            bvolver.UseVisualStyleBackColor = true;
            bvolver.Click += bvolver_Click;
            // 
            // bagregar
            // 
            bagregar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bagregar.Location = new Point(155, 78);
            bagregar.Name = "bagregar";
            bagregar.Size = new Size(102, 39);
            bagregar.TabIndex = 57;
            bagregar.Text = "Agregar";
            bagregar.UseVisualStyleBackColor = true;
            bagregar.Click += bagregar_Click;
            // 
            // Frm14
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(434, 346);
            Controls.Add(label1);
            Controls.Add(blimpiar);
            Controls.Add(labelnum);
            Controls.Add(txtnum);
            Controls.Add(labelre);
            Controls.Add(bvolver);
            Controls.Add(bagregar);
            Name = "Frm14";
            Text = "ejercicio 14";
            Load += Frm14_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button blimpiar;
        private Label labelnum;
        private TextBox txtnum;
        private Label labelre;
        private Button bvolver;
        private Button bagregar;
    }
}