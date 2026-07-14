namespace MENU_DE_FORMULARIOS
{
    partial class Frm11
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
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            bcalcular = new Button();
            labeltotal = new Label();
            blimpiar = new Button();
            labelpb = new Label();
            labeliva = new Label();
            labeldes = new Label();
            bvolver = new Button();
            labelpv = new Label();
            txtprecio = new TextBox();
            labelprecio = new Label();
            labelnumar = new Label();
            txtnumar = new TextBox();
            label6 = new Label();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(70, 439);
            label5.Name = "label5";
            label5.Size = new Size(118, 18);
            label5.TabIndex = 64;
            label5.Text = "Total a pagar:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(88, 396);
            label4.Name = "label4";
            label4.Size = new Size(100, 18);
            label4.TabIndex = 63;
            label4.Text = "Descuento:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(76, 355);
            label3.Name = "label3";
            label3.Size = new Size(112, 18);
            label3.TabIndex = 62;
            label3.Text = "Precio bruto:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(97, 316);
            label2.Name = "label2";
            label2.Size = new Size(91, 18);
            label2.TabIndex = 61;
            label2.Text = "IVA (15%):";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(55, 278);
            label1.Name = "label1";
            label1.Size = new Size(138, 18);
            label1.TabIndex = 60;
            label1.Text = "Precio de venta:";
            // 
            // bcalcular
            // 
            bcalcular.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bcalcular.Location = new Point(97, 107);
            bcalcular.Name = "bcalcular";
            bcalcular.Size = new Size(102, 39);
            bcalcular.TabIndex = 59;
            bcalcular.Text = "Calcular";
            bcalcular.UseVisualStyleBackColor = true;
            bcalcular.Click += bcalcular_Click;
            // 
            // labeltotal
            // 
            labeltotal.AutoSize = true;
            labeltotal.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labeltotal.Location = new Point(218, 439);
            labeltotal.Name = "labeltotal";
            labeltotal.Size = new Size(18, 18);
            labeltotal.TabIndex = 58;
            labeltotal.Text = "0";
            // 
            // blimpiar
            // 
            blimpiar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            blimpiar.Location = new Point(230, 107);
            blimpiar.Name = "blimpiar";
            blimpiar.Size = new Size(102, 39);
            blimpiar.TabIndex = 57;
            blimpiar.Text = "limpiar";
            blimpiar.UseVisualStyleBackColor = true;
            blimpiar.Click += blimpiar_Click;
            // 
            // labelpb
            // 
            labelpb.AutoSize = true;
            labelpb.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelpb.Location = new Point(219, 355);
            labelpb.Name = "labelpb";
            labelpb.Size = new Size(18, 18);
            labelpb.TabIndex = 56;
            labelpb.Text = "0";
            // 
            // labeliva
            // 
            labeliva.AutoSize = true;
            labeliva.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labeliva.Location = new Point(219, 316);
            labeliva.Name = "labeliva";
            labeliva.Size = new Size(18, 18);
            labeliva.TabIndex = 55;
            labeliva.Text = "0";
            // 
            // labeldes
            // 
            labeldes.AutoSize = true;
            labeldes.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labeldes.Location = new Point(218, 396);
            labeldes.Name = "labeldes";
            labeldes.Size = new Size(18, 18);
            labeldes.TabIndex = 54;
            labeldes.Text = "0";
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(170, 507);
            bvolver.Name = "bvolver";
            bvolver.Size = new Size(78, 39);
            bvolver.TabIndex = 53;
            bvolver.Text = "volver";
            bvolver.UseVisualStyleBackColor = true;
            bvolver.Click += bvolver_Click;
            // 
            // labelpv
            // 
            labelpv.AutoSize = true;
            labelpv.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelpv.Location = new Point(219, 278);
            labelpv.Name = "labelpv";
            labelpv.Size = new Size(18, 18);
            labelpv.TabIndex = 52;
            labelpv.Text = "0";
            // 
            // txtprecio
            // 
            txtprecio.Location = new Point(218, 21);
            txtprecio.Name = "txtprecio";
            txtprecio.Size = new Size(129, 23);
            txtprecio.TabIndex = 50;
            // 
            // labelprecio
            // 
            labelprecio.AutoSize = true;
            labelprecio.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelprecio.Location = new Point(41, 21);
            labelprecio.Name = "labelprecio";
            labelprecio.Size = new Size(158, 18);
            labelprecio.TabIndex = 49;
            labelprecio.Text = "Precio del articulo:";
            // 
            // labelnumar
            // 
            labelnumar.AutoSize = true;
            labelnumar.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelnumar.Location = new Point(41, 55);
            labelnumar.Name = "labelnumar";
            labelnumar.Size = new Size(174, 18);
            labelnumar.TabIndex = 65;
            labelnumar.Text = "Numero de articulos:";
            // 
            // txtnumar
            // 
            txtnumar.Location = new Point(218, 55);
            txtnumar.Name = "txtnumar";
            txtnumar.Size = new Size(129, 23);
            txtnumar.TabIndex = 66;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial Rounded MT Bold", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(55, 207);
            label6.Name = "label6";
            label6.Size = new Size(206, 24);
            label6.TabIndex = 67;
            label6.Text = "Datos de la factura:";
            // 
            // Frm11
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(409, 584);
            Controls.Add(label6);
            Controls.Add(txtnumar);
            Controls.Add(labelnumar);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(bcalcular);
            Controls.Add(labeltotal);
            Controls.Add(blimpiar);
            Controls.Add(labelpb);
            Controls.Add(labeliva);
            Controls.Add(labeldes);
            Controls.Add(bvolver);
            Controls.Add(labelpv);
            Controls.Add(txtprecio);
            Controls.Add(labelprecio);
            Name = "Frm11";
            Text = "ejercicio 11";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button bcalcular;
        private Label labeltotal;
        private Button blimpiar;
        private Label labelpb;
        private Label labeliva;
        private Label labeldes;
        private Button bvolver;
        private Label labelpv;
        private TextBox txtprecio;
        private Label labelprecio;
        private Label labelnumar;
        private TextBox txtnumar;
        private Label label6;
    }
}