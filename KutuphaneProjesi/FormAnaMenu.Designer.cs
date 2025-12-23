namespace KutuphaneProjesi
{
    partial class FormAnaMenu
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
            this.btnKitapGit = new System.Windows.Forms.Button();
            this.btnUyeGit = new System.Windows.Forms.Button();
            this.btnEmanetGit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnKitapGit
            // 
            this.btnKitapGit.Location = new System.Drawing.Point(129, 151);
            this.btnKitapGit.Name = "btnKitapGit";
            this.btnKitapGit.Size = new System.Drawing.Size(167, 61);
            this.btnKitapGit.TabIndex = 0;
            this.btnKitapGit.Text = "KİTAP İŞLEMLERİ";
            this.btnKitapGit.UseVisualStyleBackColor = true;
            this.btnKitapGit.Click += new System.EventHandler(this.btnKitapGit_Click_1);
            // 
            // btnUyeGit
            // 
            this.btnUyeGit.Location = new System.Drawing.Point(327, 151);
            this.btnUyeGit.Name = "btnUyeGit";
            this.btnUyeGit.Size = new System.Drawing.Size(167, 61);
            this.btnUyeGit.TabIndex = 1;
            this.btnUyeGit.Text = "ÜYE İŞLEMLERİ";
            this.btnUyeGit.UseVisualStyleBackColor = true;
            this.btnUyeGit.Click += new System.EventHandler(this.btnUyeGit_Click_1);
            // 
            // btnEmanetGit
            // 
            this.btnEmanetGit.Location = new System.Drawing.Point(525, 151);
            this.btnEmanetGit.Name = "btnEmanetGit";
            this.btnEmanetGit.Size = new System.Drawing.Size(167, 61);
            this.btnEmanetGit.TabIndex = 2;
            this.btnEmanetGit.Text = "EMANET İŞLEMLERİ";
            this.btnEmanetGit.UseVisualStyleBackColor = true;
            this.btnEmanetGit.Click += new System.EventHandler(this.btnEmanetGit_Click_1);
            // 
            // FormAnaMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnEmanetGit);
            this.Controls.Add(this.btnUyeGit);
            this.Controls.Add(this.btnKitapGit);
            this.Name = "FormAnaMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormAnaMenu";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnKitapGit;
        private System.Windows.Forms.Button btnUyeGit;
        private System.Windows.Forms.Button btnEmanetGit;
    }
}