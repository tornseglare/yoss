namespace FSS
{
    partial class DonateForm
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
            this.txtBoxResult = new System.Windows.Forms.TextBox();
            this.btnDonate = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pBoxDonatedBadge = new System.Windows.Forms.PictureBox();
            this.panelDonated = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pBoxDonatedBadge)).BeginInit();
            this.panelDonated.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtBoxResult
            // 
            this.txtBoxResult.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBoxResult.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtBoxResult.Enabled = false;
            this.txtBoxResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBoxResult.Location = new System.Drawing.Point(12, 41);
            this.txtBoxResult.Multiline = true;
            this.txtBoxResult.Name = "txtBoxResult";
            this.txtBoxResult.ReadOnly = true;
            this.txtBoxResult.Size = new System.Drawing.Size(249, 147);
            this.txtBoxResult.TabIndex = 0;
            // 
            // btnDonate
            // 
            this.btnDonate.Location = new System.Drawing.Point(12, 194);
            this.btnDonate.Name = "btnDonate";
            this.btnDonate.Size = new System.Drawing.Size(249, 32);
            this.btnDonate.TabIndex = 1;
            this.btnDonate.Text = "Donate";
            this.btnDonate.UseVisualStyleBackColor = true;
            this.btnDonate.Visible = false;
            this.btnDonate.Click += new System.EventHandler(this.BtnDonate_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(13, 13);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(15, 20);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "-";
            // 
            // pBoxDonatedBadge
            // 
            this.pBoxDonatedBadge.Image = global::FSS.Properties.Resources.donatedBadge;
            this.pBoxDonatedBadge.Location = new System.Drawing.Point(14, 3);
            this.pBoxDonatedBadge.Name = "pBoxDonatedBadge";
            this.pBoxDonatedBadge.Size = new System.Drawing.Size(100, 100);
            this.pBoxDonatedBadge.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pBoxDonatedBadge.TabIndex = 3;
            this.pBoxDonatedBadge.TabStop = false;
            // 
            // panelDonated
            // 
            this.panelDonated.Controls.Add(this.label1);
            this.panelDonated.Controls.Add(this.pBoxDonatedBadge);
            this.panelDonated.Location = new System.Drawing.Point(1, 194);
            this.panelDonated.Name = "panelDonated";
            this.panelDonated.Size = new System.Drawing.Size(271, 106);
            this.panelDonated.TabIndex = 4;
            this.panelDonated.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(120, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(143, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Thank you for donating!";
            // 
            // DonateForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(273, 300);
            this.Controls.Add(this.panelDonated);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnDonate);
            this.Controls.Add(this.txtBoxResult);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "DonateForm";
            this.ShowInTaskbar = false;
            this.Text = "Donate";
            this.TopMost = true;
            ((System.ComponentModel.ISupportInitialize)(this.pBoxDonatedBadge)).EndInit();
            this.panelDonated.ResumeLayout(false);
            this.panelDonated.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtBoxResult;
        private System.Windows.Forms.Button btnDonate;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox pBoxDonatedBadge;
        private System.Windows.Forms.Panel panelDonated;
        private System.Windows.Forms.Label label1;
    }
}