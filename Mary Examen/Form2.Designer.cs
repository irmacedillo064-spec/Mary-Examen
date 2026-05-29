namespace Mary_Examen
{
    partial class Form2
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
            this.TextNota1 = new System.Windows.Forms.TextBox();
            this.TextNota2 = new System.Windows.Forms.TextBox();
            this.TextNota3 = new System.Windows.Forms.TextBox();
            this.TextNota4 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // TextNota1
            // 
            this.TextNota1.Location = new System.Drawing.Point(361, 79);
            this.TextNota1.Name = "TextNota1";
            this.TextNota1.Size = new System.Drawing.Size(100, 20);
            this.TextNota1.TabIndex = 0;
            // 
            // TextNota2
            // 
            this.TextNota2.Location = new System.Drawing.Point(361, 128);
            this.TextNota2.Name = "TextNota2";
            this.TextNota2.Size = new System.Drawing.Size(100, 20);
            this.TextNota2.TabIndex = 1;
            // 
            // TextNota3
            // 
            this.TextNota3.Location = new System.Drawing.Point(361, 177);
            this.TextNota3.Name = "TextNota3";
            this.TextNota3.Size = new System.Drawing.Size(100, 20);
            this.TextNota3.TabIndex = 2;
            // 
            // TextNota4
            // 
            this.TextNota4.Location = new System.Drawing.Point(361, 233);
            this.TextNota4.Name = "TextNota4";
            this.TextNota4.Size = new System.Drawing.Size(100, 20);
            this.TextNota4.TabIndex = 3;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(229, 126);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 4;
            this.button1.Text = "calcular";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.TextNota4);
            this.Controls.Add(this.TextNota3);
            this.Controls.Add(this.TextNota2);
            this.Controls.Add(this.TextNota1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TextNota1;
        private System.Windows.Forms.TextBox TextNota2;
        private System.Windows.Forms.TextBox TextNota3;
        private System.Windows.Forms.TextBox TextNota4;
        private System.Windows.Forms.Button button1;
    }
}