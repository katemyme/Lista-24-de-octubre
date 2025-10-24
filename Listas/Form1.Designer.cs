namespace Listas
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
            this.lbFrutas = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblListaO = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tbFrutas = new System.Windows.Forms.TextBox();
            this.btnOrdenar = new System.Windows.Forms.Button();
            this.btnRemover = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 93);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Lista de frutas";
            // 
            // lbFrutas
            // 
            this.lbFrutas.Location = new System.Drawing.Point(12, 126);
            this.lbFrutas.Name = "lbFrutas";
            this.lbFrutas.Size = new System.Drawing.Size(267, 23);
            this.lbFrutas.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 166);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Lista ordenada";
            // 
            // lblListaO
            // 
            this.lblListaO.Location = new System.Drawing.Point(15, 206);
            this.lblListaO.Name = "lblListaO";
            this.lblListaO.Size = new System.Drawing.Size(234, 23);
            this.lblListaO.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 54);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(184, 16);
            this.label4.TabIndex = 4;
            this.label4.Text = "Agregue un elementoa la lista";
            // 
            // tbFrutas
            // 
            this.tbFrutas.Location = new System.Drawing.Point(228, 54);
            this.tbFrutas.Name = "tbFrutas";
            this.tbFrutas.Size = new System.Drawing.Size(100, 22);
            this.tbFrutas.TabIndex = 5;
            this.tbFrutas.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbFrutas_KeyDown);
            // 
            // btnOrdenar
            // 
            this.btnOrdenar.Location = new System.Drawing.Point(204, 166);
            this.btnOrdenar.Name = "btnOrdenar";
            this.btnOrdenar.Size = new System.Drawing.Size(181, 23);
            this.btnOrdenar.TabIndex = 6;
            this.btnOrdenar.Text = "Ordenar lista";
            this.btnOrdenar.UseVisualStyleBackColor = true;
            this.btnOrdenar.Click += new System.EventHandler(this.btnOrdenar_Click);
            // 
            // btnRemover
            // 
            this.btnRemover.Location = new System.Drawing.Point(451, 52);
            this.btnRemover.Name = "btnRemover";
            this.btnRemover.Size = new System.Drawing.Size(75, 23);
            this.btnRemover.TabIndex = 7;
            this.btnRemover.Text = "Remover";
            this.btnRemover.UseVisualStyleBackColor = true;
            this.btnRemover.Click += new System.EventHandler(this.btnRemover_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnRemover);
            this.Controls.Add(this.btnOrdenar);
            this.Controls.Add(this.tbFrutas);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblListaO);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lbFrutas);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbFrutas;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblListaO;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbFrutas;
        private System.Windows.Forms.Button btnOrdenar;
        private System.Windows.Forms.Button btnRemover;
    }
}

