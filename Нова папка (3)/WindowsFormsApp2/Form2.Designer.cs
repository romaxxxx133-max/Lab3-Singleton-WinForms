namespace WindowsFormsApp2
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
            this.btnTestForm2 = new System.Windows.Forms.Button();
            this.lblInfo2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnTestForm2
            // 
            this.btnTestForm2.Location = new System.Drawing.Point(414, 157);
            this.btnTestForm2.Name = "btnTestForm2";
            this.btnTestForm2.Size = new System.Drawing.Size(180, 74);
            this.btnTestForm2.TabIndex = 0;
            this.btnTestForm2.Text = "Form2: Test";
            this.btnTestForm2.UseVisualStyleBackColor = true;
            this.btnTestForm2.Click += new System.EventHandler(this.btnTestForm2_Click);
            // 
            // lblInfo2
            // 
            this.lblInfo2.AutoSize = true;
            this.lblInfo2.Location = new System.Drawing.Point(685, 349);
            this.lblInfo2.Name = "lblInfo2";
            this.lblInfo2.Size = new System.Drawing.Size(35, 13);
            this.lblInfo2.TabIndex = 1;
            this.lblInfo2.Text = "label1";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1379, 626);
            this.Controls.Add(this.lblInfo2);
            this.Controls.Add(this.btnTestForm2);
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnTestForm2;
        private System.Windows.Forms.Label lblInfo2;
    }
}