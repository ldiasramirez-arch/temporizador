namespace temporizador
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtValor = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbUnidadOrigen = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbUnidaDestino = new System.Windows.Forms.ComboBox();
            this.btnComvertir = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.txtResultado = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "valor a comvertir";
            // 
            // txtValor
            // 
            this.txtValor.Location = new System.Drawing.Point(119, 47);
            this.txtValor.Name = "txtValor";
            this.txtValor.Size = new System.Drawing.Size(100, 20);
            this.txtValor.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(19, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "de";
            // 
            // cmbUnidadOrigen
            // 
            this.cmbUnidadOrigen.FormattingEnabled = true;
            this.cmbUnidadOrigen.Items.AddRange(new object[] {
            "\"metros\"",
            "\"centimetros\"",
            "\"pulgadas\""});
            this.cmbUnidadOrigen.Location = new System.Drawing.Point(119, 83);
            this.cmbUnidadOrigen.Name = "cmbUnidadOrigen";
            this.cmbUnidadOrigen.Size = new System.Drawing.Size(121, 21);
            this.cmbUnidadOrigen.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 125);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(13, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "a";
            // 
            // cmbUnidaDestino
            // 
            this.cmbUnidaDestino.FormattingEnabled = true;
            this.cmbUnidaDestino.Items.AddRange(new object[] {
            "\"metros\"",
            "\"centimetros\"",
            " \"pulgadas\""});
            this.cmbUnidaDestino.Location = new System.Drawing.Point(119, 122);
            this.cmbUnidaDestino.Name = "cmbUnidaDestino";
            this.cmbUnidaDestino.Size = new System.Drawing.Size(121, 21);
            this.cmbUnidaDestino.TabIndex = 5;
            // 
            // btnComvertir
            // 
            this.btnComvertir.Location = new System.Drawing.Point(12, 164);
            this.btnComvertir.Name = "btnComvertir";
            this.btnComvertir.Size = new System.Drawing.Size(75, 23);
            this.btnComvertir.TabIndex = 6;
            this.btnComvertir.Text = "button1";
            this.btnComvertir.UseVisualStyleBackColor = true;
            this.btnComvertir.Click += new System.EventHandler(this.btnComvertir_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 206);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(50, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "resultado";
            // 
            // txtResultado
            // 
            this.txtResultado.Location = new System.Drawing.Point(119, 206);
            this.txtResultado.Name = "txtResultado";
            this.txtResultado.Size = new System.Drawing.Size(100, 20);
            this.txtResultado.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtResultado);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnComvertir);
            this.Controls.Add(this.cmbUnidaDestino);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbUnidadOrigen);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtValor);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtValor;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbUnidadOrigen;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbUnidaDestino;
        private System.Windows.Forms.Button btnComvertir;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtResultado;
    }
}

