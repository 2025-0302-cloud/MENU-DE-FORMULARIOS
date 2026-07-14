namespace MENU_DE_FORMULARIOS
{
    partial class Frm16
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
            labelletra = new Label();
            txtletra = new TextBox();
            bvolver = new Button();
            bingresar = new Button();
            lbhistorial = new ListBox();
            SuspendLayout();
            // 
            // blimpiar
            // 
            blimpiar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            blimpiar.Location = new Point(58, 348);
            blimpiar.Name = "blimpiar";
            blimpiar.Size = new Size(102, 39);
            blimpiar.TabIndex = 69;
            blimpiar.Text = "limpiar";
            blimpiar.UseVisualStyleBackColor = true;
            blimpiar.Click += blimpiar_Click;
            // 
            // labelletra
            // 
            labelletra.AutoSize = true;
            labelletra.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelletra.Location = new Point(41, 44);
            labelletra.Name = "labelletra";
            labelletra.Size = new Size(172, 18);
            labelletra.TabIndex = 68;
            labelletra.Text = "Ingrese un caracter:";
            // 
            // txtletra
            // 
            txtletra.Location = new Point(235, 44);
            txtletra.Name = "txtletra";
            txtletra.Size = new Size(129, 23);
            txtletra.TabIndex = 67;
            // 
            // bvolver
            // 
            bvolver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bvolver.Location = new Point(225, 350);
            bvolver.Name = "bvolver";
            bvolver.Size = new Size(102, 38);
            bvolver.TabIndex = 65;
            bvolver.Text = "volver";
            bvolver.UseVisualStyleBackColor = true;
            bvolver.Click += bvolver_Click;
            // 
            // bingresar
            // 
            bingresar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bingresar.Location = new Point(134, 94);
            bingresar.Name = "bingresar";
            bingresar.Size = new Size(136, 39);
            bingresar.TabIndex = 64;
            bingresar.Text = "ingresar";
            bingresar.UseVisualStyleBackColor = true;
            bingresar.Click += bcomprobar_Click;
            // 
            // lbhistorial
            // 
            lbhistorial.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbhistorial.FormattingEnabled = true;
            lbhistorial.Location = new Point(58, 197);
            lbhistorial.Name = "lbhistorial";
            lbhistorial.Size = new Size(269, 109);
            lbhistorial.TabIndex = 70;
            // 
            // Frm16
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(419, 448);
            Controls.Add(lbhistorial);
            Controls.Add(blimpiar);
            Controls.Add(labelletra);
            Controls.Add(txtletra);
            Controls.Add(bvolver);
            Controls.Add(bingresar);
            Name = "Frm16";
            Text = "ejercicio 16";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button blimpiar;
        private Label labelletra;
        private TextBox txtletra;
        private Button bvolver;
        private Button bingresar;
        private ListBox lbhistorial;
    }
}