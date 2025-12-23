namespace KutuphaneProjesi
{
    partial class FormEmanet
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbUye = new System.Windows.Forms.ComboBox();
            this.cmbKitap = new System.Windows.Forms.ComboBox();
            this.btnVer = new System.Windows.Forms.Button();
            this.btnAl = new System.Windows.Forms.Button();
            this.gridEmanet = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.gridEmanet)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(285, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Üye Seç:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(285, 93);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Kitap Seç:";
            // 
            // cmbUye
            // 
            this.cmbUye.FormattingEnabled = true;
            this.cmbUye.Location = new System.Drawing.Point(358, 55);
            this.cmbUye.Name = "cmbUye";
            this.cmbUye.Size = new System.Drawing.Size(121, 24);
            this.cmbUye.TabIndex = 2;
            // 
            // cmbKitap
            // 
            this.cmbKitap.FormattingEnabled = true;
            this.cmbKitap.Location = new System.Drawing.Point(358, 90);
            this.cmbKitap.Name = "cmbKitap";
            this.cmbKitap.Size = new System.Drawing.Size(121, 24);
            this.cmbKitap.TabIndex = 3;
            // 
            // btnVer
            // 
            this.btnVer.Location = new System.Drawing.Point(288, 122);
            this.btnVer.Name = "btnVer";
            this.btnVer.Size = new System.Drawing.Size(120, 53);
            this.btnVer.TabIndex = 4;
            this.btnVer.Text = "EMANET VER";
            this.btnVer.UseVisualStyleBackColor = true;
            // 
            // btnAl
            // 
            this.btnAl.Location = new System.Drawing.Point(433, 122);
            this.btnAl.Name = "btnAl";
            this.btnAl.Size = new System.Drawing.Size(126, 53);
            this.btnAl.TabIndex = 5;
            this.btnAl.Text = "İADE AL";
            this.btnAl.UseVisualStyleBackColor = true;
            // 
            // gridEmanet
            // 
            this.gridEmanet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridEmanet.Location = new System.Drawing.Point(12, 25);
            this.gridEmanet.Name = "gridEmanet";
            this.gridEmanet.RowHeadersWidth = 51;
            this.gridEmanet.RowTemplate.Height = 24;
            this.gridEmanet.Size = new System.Drawing.Size(240, 150);
            this.gridEmanet.TabIndex = 6;
            // 
            // FormEmanet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(863, 524);
            this.Controls.Add(this.gridEmanet);
            this.Controls.Add(this.btnAl);
            this.Controls.Add(this.btnVer);
            this.Controls.Add(this.cmbKitap);
            this.Controls.Add(this.cmbUye);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FormEmanet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormEmanet";
            this.Load += new System.EventHandler(this.FormEmanet_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridEmanet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbUye;
        private System.Windows.Forms.ComboBox cmbKitap;
        private System.Windows.Forms.Button btnVer;
        private System.Windows.Forms.Button btnAl;
        private System.Windows.Forms.DataGridView gridEmanet;
    }
}