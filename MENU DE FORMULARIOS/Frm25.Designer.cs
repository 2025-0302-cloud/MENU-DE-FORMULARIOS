namespace MENU_DE_FORMULARIOS
{
    partial class Frm25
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
            label3 = new Label();
            label1 = new Label();
            blimpiar = new Button();
            txtnum = new TextBox();
            labelre = new Label();
            bvolver = new Button();
            bagregar = new Button();
            bterminar = new Button();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Rounded MT Bold", 15.75F);
            label3.Location = new Point(164, 200);
            label3.Name = "label3";
            label3.Size = new Size(68, 24);
            label3.TabIndex = 95;
            label3.Text = "Total:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(58, 67);
            label1.Name = "label1";
            label1.Size = new Size(217, 18);
            label1.TabIndex = 92;
            label1.Text = "Ingrese el primer numero: ";
            // 
            // blimpiar
            // 
            blimpiar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            blimpiar.Location = new Point(256, 119);
            blimpiar.Name = "blimpiar";
            blimpiar.Size = new Size(102, 39);
            blimpiar.TabIndex = 91;
            blimpiar.Text = "limpiar";
            blimpiar.UseVisualStyleBackColor = true;
            blimpiar.Click += blimpiar_Click;
            // 
            // txtnum
            // 
            txtnum.Location = new Point(291, 67);
            txtnum.Name = "txtnum";
            txtnum.Size = new Size(129, 23);
            txtnum.TabIndex = 89;
            // 
            // labelre
            // 
            labelre.AutoSize = true;
            labelre.Font = new Font("Arial Rounded MT Bold", 15.75F);
            labelre.Location = new Point(236, 200);
            labelre.Name = "labelre";
            labelre.Size = new Size(17, 24);
            labelre.TabIndex = 88;
            labelre.Text = ".";
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(187, 373);
            bvolver.Name = "bvolver";
            bvolver.Size = new Size(102, 38);
            bvolver.TabIndex = 87;
            bvolver.Text = "volver";
            bvolver.UseVisualStyleBackColor = true;
            bvolver.Click += bvolver_Click;
            // 
            // bagregar
            // 
            bagregar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bagregar.Location = new Point(130, 119);
            bagregar.Name = "bagregar";
            bagregar.Size = new Size(102, 39);
            bagregar.TabIndex = 86;
            bagregar.Text = "Agregar";
            bagregar.UseVisualStyleBackColor = true;
            bagregar.Click += bagregar_Click;
            // 
            // bterminar
            // 
            bterminar.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bterminar.Location = new Point(187, 267);
            bterminar.Name = "bterminar";
            bterminar.Size = new Size(102, 38);
            bterminar.TabIndex = 96;
            bterminar.Text = "Terminar";
            bterminar.UseVisualStyleBackColor = true;
            bterminar.Click += bterminar_Click;
            // 
            // Frm25
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(472, 440);
            Controls.Add(bterminar);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(blimpiar);
            Controls.Add(txtnum);
            Controls.Add(labelre);
            Controls.Add(bvolver);
            Controls.Add(bagregar);
            Name = "Frm25";
            Text = "ejercicio 25";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labeldivi;
        private Label labelmulti;
        private Label labelresta;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox txtnum2;
        private Label label2;
        private Label label1;
        private Button blimpiar;
        private TextBox txtnum;
        private Label labelsuma;
        private Button bvolver;
        private Button bagregar;
        private Button bterminar;
        private Label labelre;
    }
}