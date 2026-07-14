namespace MENU_DE_FORMULARIOS
{
    partial class Frm7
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
            labeltra2 = new Label();
            bagregar = new Button();
            biniciar = new Button();
            txtcantidad = new TextBox();
            labeltra = new Label();
            labeltotal = new Label();
            txthoras = new TextBox();
            txttarifa = new TextBox();
            label1 = new Label();
            label2 = new Label();
            blimpiar = new Button();
            SuspendLayout();
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(217, 442);
            bvolver.Name = "bvolver";
            bvolver.Size = new Size(78, 29);
            bvolver.TabIndex = 23;
            bvolver.Text = "volver";
            bvolver.UseVisualStyleBackColor = true;
            bvolver.Click += bvolver_Click;
            // 
            // labeltra2
            // 
            labeltra2.AutoSize = true;
            labeltra2.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labeltra2.Location = new Point(61, 183);
            labeltra2.Name = "labeltra2";
            labeltra2.Size = new Size(115, 18);
            labeltra2.TabIndex = 22;
            labeltra2.Text = "Trabajador 1:";
            // 
            // bagregar
            // 
            bagregar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bagregar.Location = new Point(193, 324);
            bagregar.Name = "bagregar";
            bagregar.Size = new Size(102, 54);
            bagregar.TabIndex = 21;
            bagregar.Text = "agregar trabajador";
            bagregar.UseVisualStyleBackColor = true;
            bagregar.Click += bagregar_Click;
            // 
            // biniciar
            // 
            biniciar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            biniciar.Location = new Point(165, 97);
            biniciar.Name = "biniciar";
            biniciar.Size = new Size(102, 39);
            biniciar.TabIndex = 20;
            biniciar.Text = "iniciar";
            biniciar.UseVisualStyleBackColor = true;
            biniciar.Click += biniciar_Click;
            // 
            // txtcantidad
            // 
            txtcantidad.Location = new Point(365, 33);
            txtcantidad.Name = "txtcantidad";
            txtcantidad.Size = new Size(129, 23);
            txtcantidad.TabIndex = 19;
            // 
            // labeltra
            // 
            labeltra.AutoSize = true;
            labeltra.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labeltra.Location = new Point(52, 33);
            labeltra.Name = "labeltra";
            labeltra.Size = new Size(297, 18);
            labeltra.TabIndex = 18;
            labeltra.Text = "Ingrese la cantidad de trabajadores:\r\n";
            // 
            // labeltotal
            // 
            labeltotal.AutoSize = true;
            labeltotal.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labeltotal.Location = new Point(61, 398);
            labeltotal.Name = "labeltotal";
            labeltotal.Size = new Size(145, 18);
            labeltotal.TabIndex = 24;
            labeltotal.Text = "Total acumulado:";
            // 
            // txthoras
            // 
            txthoras.Location = new Point(217, 221);
            txthoras.Name = "txthoras";
            txthoras.Size = new Size(129, 23);
            txthoras.TabIndex = 25;
            // 
            // txttarifa
            // 
            txttarifa.Location = new Point(217, 260);
            txttarifa.Name = "txttarifa";
            txttarifa.Size = new Size(129, 23);
            txttarifa.TabIndex = 26;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(41, 221);
            label1.Name = "label1";
            label1.Size = new Size(151, 18);
            label1.TabIndex = 27;
            label1.Text = "Horas trabajadas:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(133, 260);
            label2.Name = "label2";
            label2.Size = new Size(59, 18);
            label2.TabIndex = 28;
            label2.Text = "Tarifa:";
            // 
            // blimpiar
            // 
            blimpiar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            blimpiar.Location = new Point(379, 331);
            blimpiar.Name = "blimpiar";
            blimpiar.Size = new Size(102, 39);
            blimpiar.TabIndex = 29;
            blimpiar.Text = "limpiar";
            blimpiar.UseVisualStyleBackColor = true;
            blimpiar.Click += blimpiar_Click;
            // 
            // Frm7
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(539, 500);
            Controls.Add(blimpiar);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txttarifa);
            Controls.Add(txthoras);
            Controls.Add(labeltotal);
            Controls.Add(bvolver);
            Controls.Add(labeltra2);
            Controls.Add(bagregar);
            Controls.Add(biniciar);
            Controls.Add(txtcantidad);
            Controls.Add(labeltra);
            Name = "Frm7";
            Text = "ejercicio 7";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button bvolver;
        private Label labeltra2;
        private Button bagregar;
        private Button biniciar;
        private TextBox txtcantidad;
        private Label labeltra;
        private Label labeltotal;
        private TextBox txthoras;
        private TextBox txttarifa;
        private Label label1;
        private Label label2;
        private Button blimpiar;
    }
}