namespace _3NLIDTS_JOSEGRAJALES_03C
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
            this.lbl1 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.lbl3 = new System.Windows.Forms.Label();
            this.btt1 = new System.Windows.Forms.Button();
            this.lbl4 = new System.Windows.Forms.Label();
            this.txt1 = new System.Windows.Forms.TextBox();
            this.txt3 = new System.Windows.Forms.TextBox();
            this.txt2 = new System.Windows.Forms.TextBox();
            this.btt2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Location = new System.Drawing.Point(50, 96);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(63, 16);
            this.lbl1.TabIndex = 0;
            this.lbl1.Text = "CELCIUS";
            this.lbl1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lbl2
            // 
            this.lbl2.AutoSize = true;
            this.lbl2.Location = new System.Drawing.Point(34, 142);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(94, 16);
            this.lbl2.TabIndex = 1;
            this.lbl2.Text = "FAHRENHEIT";
            this.lbl2.Click += new System.EventHandler(this.label2_Click);
            // 
            // lbl3
            // 
            this.lbl3.AutoSize = true;
            this.lbl3.Location = new System.Drawing.Point(50, 183);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(53, 16);
            this.lbl3.TabIndex = 2;
            this.lbl3.Text = "KELVIN";
            this.lbl3.Click += new System.EventHandler(this.label3_Click);
            // 
            // btt1
            // 
            this.btt1.Location = new System.Drawing.Point(207, 294);
            this.btt1.Name = "btt1";
            this.btt1.Size = new System.Drawing.Size(88, 23);
            this.btt1.TabIndex = 3;
            this.btt1.Text = "CALCULAR";
            this.btt1.UseVisualStyleBackColor = true;
            // 
            // lbl4
            // 
            this.lbl4.AutoSize = true;
            this.lbl4.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl4.Location = new System.Drawing.Point(249, 9);
            this.lbl4.Name = "lbl4";
            this.lbl4.Size = new System.Drawing.Size(257, 32);
            this.lbl4.TabIndex = 4;
            this.lbl4.Text = "TEMPERATURAS";
            // 
            // txt1
            // 
            this.txt1.Location = new System.Drawing.Point(134, 97);
            this.txt1.Name = "txt1";
            this.txt1.Size = new System.Drawing.Size(338, 22);
            this.txt1.TabIndex = 5;
            this.txt1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txt3
            // 
            this.txt3.Location = new System.Drawing.Point(134, 177);
            this.txt3.Name = "txt3";
            this.txt3.Size = new System.Drawing.Size(338, 22);
            this.txt3.TabIndex = 6;
            this.txt3.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // txt2
            // 
            this.txt2.Location = new System.Drawing.Point(134, 136);
            this.txt2.Name = "txt2";
            this.txt2.Size = new System.Drawing.Size(338, 22);
            this.txt2.TabIndex = 7;
            this.txt2.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // btt2
            // 
            this.btt2.Location = new System.Drawing.Point(384, 294);
            this.btt2.Name = "btt2";
            this.btt2.Size = new System.Drawing.Size(88, 23);
            this.btt2.TabIndex = 8;
            this.btt2.Text = "LIMPIAR";
            this.btt2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(819, 460);
            this.Controls.Add(this.btt2);
            this.Controls.Add(this.txt2);
            this.Controls.Add(this.txt3);
            this.Controls.Add(this.txt1);
            this.Controls.Add(this.lbl4);
            this.Controls.Add(this.btt1);
            this.Controls.Add(this.lbl3);
            this.Controls.Add(this.lbl2);
            this.Controls.Add(this.lbl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.Button btt1;
        private System.Windows.Forms.Label lbl4;
        private System.Windows.Forms.TextBox txt1;
        private System.Windows.Forms.TextBox txt3;
        private System.Windows.Forms.TextBox txt2;
        private System.Windows.Forms.Button btt2;
    }
}

