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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DonateForm));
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
            this.txtBoxResult.Location = new System.Drawing.Point(16, 50);
            this.txtBoxResult.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtBoxResult.Multiline = true;
            this.txtBoxResult.Name = "txtBoxResult";
            this.txtBoxResult.ReadOnly = true;
            this.txtBoxResult.Size = new System.Drawing.Size(332, 181);
            this.txtBoxResult.TabIndex = 0;
            // 
            // btnDonate
            // 
            this.btnDonate.Location = new System.Drawing.Point(16, 239);
            this.btnDonate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDonate.Name = "btnDonate";
            this.btnDonate.Size = new System.Drawing.Size(332, 39);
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
            this.lblTitle.Location = new System.Drawing.Point(17, 16);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(20, 25);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "-";
            // 
            // pBoxDonatedBadge
            // 
            this.pBoxDonatedBadge.Image = global::FSS.Properties.Resources.donatedBadge;
            this.pBoxDonatedBadge.Location = new System.Drawing.Point(19, 4);
            this.pBoxDonatedBadge.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pBoxDonatedBadge.Name = "pBoxDonatedBadge";
            this.pBoxDonatedBadge.Size = new System.Drawing.Size(133, 123);
            this.pBoxDonatedBadge.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pBoxDonatedBadge.TabIndex = 3;
            this.pBoxDonatedBadge.TabStop = false;
            // 
            // panelDonated
            // 
            this.panelDonated.Controls.Add(this.label1);
            this.panelDonated.Controls.Add(this.pBoxDonatedBadge);
            this.panelDonated.Location = new System.Drawing.Point(1, 239);
            this.panelDonated.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelDonated.Name = "panelDonated";
            this.panelDonated.Size = new System.Drawing.Size(361, 130);
            this.panelDonated.TabIndex = 4;
            this.panelDonated.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(160, 58);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(181, 17);
            this.label1.TabIndex = 5;
            this.label1.Text = "Thank you for donating!";
            // 
            // DonateForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(364, 369);
            this.Controls.Add(this.panelDonated);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnDonate);
            this.Controls.Add(this.txtBoxResult);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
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