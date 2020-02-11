namespace FSS
{
    partial class SettingsForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
            this.btnEditSource = new System.Windows.Forms.Button();
            this.chkBoxStartWhenWindowsStarts = new System.Windows.Forms.CheckBox();
            this.numericUpDownMinutesBeforeStart = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnStartScreenSaver = new System.Windows.Forms.Button();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.btnAbout = new System.Windows.Forms.Button();
            this.btnCloseScreenSaver = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.numericUpDownProcessorUsage = new System.Windows.Forms.NumericUpDown();
            this.btnSelectJavascript = new System.Windows.Forms.Button();
            this.lblFilename = new System.Windows.Forms.Label();
            this.btnReloadPage = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnShowPage = new System.Windows.Forms.Button();
            this.btnDonate = new System.Windows.Forms.Button();
            this.toolTipDonatedBadge = new System.Windows.Forms.ToolTip(this.components);
            this.chkBoxPauseScreensaver = new System.Windows.Forms.CheckBox();
            this.pBoxDonatedBadge = new System.Windows.Forms.PictureBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tpSettings = new System.Windows.Forms.TabPage();
            this.tpJavascript = new System.Windows.Forms.TabPage();
            this.pBoxDownloadMore = new System.Windows.Forms.PictureBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblFileChanged = new System.Windows.Forms.Label();
            this.cmboxSelectFile = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMinutesBeforeStart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownProcessorUsage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBoxDonatedBadge)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tpSettings.SuspendLayout();
            this.tpJavascript.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pBoxDownloadMore)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnEditSource
            // 
            this.btnEditSource.Location = new System.Drawing.Point(7, 100);
            this.btnEditSource.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEditSource.Name = "btnEditSource";
            this.btnEditSource.Size = new System.Drawing.Size(187, 41);
            this.btnEditSource.TabIndex = 8;
            this.btnEditSource.Text = "Edit javascript";
            this.btnEditSource.UseVisualStyleBackColor = true;
            this.btnEditSource.Click += new System.EventHandler(this.btnEditSource_Click);
            // 
            // chkBoxStartWhenWindowsStarts
            // 
            this.chkBoxStartWhenWindowsStarts.AutoSize = true;
            this.chkBoxStartWhenWindowsStarts.Checked = true;
            this.chkBoxStartWhenWindowsStarts.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkBoxStartWhenWindowsStarts.Location = new System.Drawing.Point(7, 6);
            this.chkBoxStartWhenWindowsStarts.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chkBoxStartWhenWindowsStarts.Name = "chkBoxStartWhenWindowsStarts";
            this.chkBoxStartWhenWindowsStarts.Size = new System.Drawing.Size(639, 21);
            this.chkBoxStartWhenWindowsStarts.TabIndex = 1;
            this.chkBoxStartWhenWindowsStarts.Text = "Start screensaver when Windows starts (if not checked you must start the screensa" +
    "ver manually)";
            this.chkBoxStartWhenWindowsStarts.UseVisualStyleBackColor = true;
            this.chkBoxStartWhenWindowsStarts.CheckedChanged += new System.EventHandler(this.chkBoxStartWhenWindowsStarts_CheckedChanged);
            // 
            // numericUpDownMinutesBeforeStart
            // 
            this.numericUpDownMinutesBeforeStart.Location = new System.Drawing.Point(209, 38);
            this.numericUpDownMinutesBeforeStart.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.numericUpDownMinutesBeforeStart.Maximum = new decimal(new int[] {
            120,
            0,
            0,
            0});
            this.numericUpDownMinutesBeforeStart.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownMinutesBeforeStart.Name = "numericUpDownMinutesBeforeStart";
            this.numericUpDownMinutesBeforeStart.Size = new System.Drawing.Size(136, 22);
            this.numericUpDownMinutesBeforeStart.TabIndex = 2;
            this.numericUpDownMinutesBeforeStart.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericUpDownMinutesBeforeStart.ValueChanged += new System.EventHandler(this.numericUpDownMinutesBeforeStart_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(5, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(175, 17);
            this.label1.TabIndex = 3;
            this.label1.Text = "Screensaver will start after";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(351, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 17);
            this.label2.TabIndex = 4;
            this.label2.Text = "minutes of inactivity";
            // 
            // btnStartScreenSaver
            // 
            this.btnStartScreenSaver.Location = new System.Drawing.Point(483, 362);
            this.btnStartScreenSaver.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnStartScreenSaver.Name = "btnStartScreenSaver";
            this.btnStartScreenSaver.Size = new System.Drawing.Size(159, 41);
            this.btnStartScreenSaver.TabIndex = 5;
            this.btnStartScreenSaver.Text = "Boot the matrix";
            this.btnStartScreenSaver.UseVisualStyleBackColor = true;
            this.btnStartScreenSaver.Click += new System.EventHandler(this.btnStartScreenSaver_Click);
            // 
            // btnMinimize
            // 
            this.btnMinimize.Location = new System.Drawing.Point(15, 362);
            this.btnMinimize.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(159, 41);
            this.btnMinimize.TabIndex = 4;
            this.btnMinimize.Text = "Minimize";
            this.btnMinimize.UseVisualStyleBackColor = true;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // btnAbout
            // 
            this.btnAbout.Location = new System.Drawing.Point(915, 42);
            this.btnAbout.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAbout.Name = "btnAbout";
            this.btnAbout.Size = new System.Drawing.Size(152, 41);
            this.btnAbout.TabIndex = 10;
            this.btnAbout.Text = "About";
            this.btnAbout.UseVisualStyleBackColor = true;
            this.btnAbout.Click += new System.EventHandler(this.btnAbout_Click);
            // 
            // btnCloseScreenSaver
            // 
            this.btnCloseScreenSaver.Location = new System.Drawing.Point(893, 362);
            this.btnCloseScreenSaver.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCloseScreenSaver.Name = "btnCloseScreenSaver";
            this.btnCloseScreenSaver.Size = new System.Drawing.Size(173, 41);
            this.btnCloseScreenSaver.TabIndex = 6;
            this.btnCloseScreenSaver.Text = "Exit screen saver";
            this.btnCloseScreenSaver.UseVisualStyleBackColor = true;
            this.btnCloseScreenSaver.Click += new System.EventHandler(this.btnCloseScreenSaver_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(595, 75);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 17);
            this.label4.TabIndex = 12;
            this.label4.Text = "percent";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(7, 75);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(374, 17);
            this.label5.TabIndex = 11;
            this.label5.Text = "Don\'t start screensaver until processor usage is less than ";
            // 
            // numericUpDownProcessorUsage
            // 
            this.numericUpDownProcessorUsage.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericUpDownProcessorUsage.Location = new System.Drawing.Point(441, 71);
            this.numericUpDownProcessorUsage.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.numericUpDownProcessorUsage.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericUpDownProcessorUsage.Name = "numericUpDownProcessorUsage";
            this.numericUpDownProcessorUsage.Size = new System.Drawing.Size(136, 22);
            this.numericUpDownProcessorUsage.TabIndex = 3;
            this.numericUpDownProcessorUsage.Value = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.numericUpDownProcessorUsage.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // btnSelectJavascript
            // 
            this.btnSelectJavascript.Location = new System.Drawing.Point(7, 7);
            this.btnSelectJavascript.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSelectJavascript.Name = "btnSelectJavascript";
            this.btnSelectJavascript.Size = new System.Drawing.Size(187, 41);
            this.btnSelectJavascript.TabIndex = 7;
            this.btnSelectJavascript.Text = "Select javascript";
            this.btnSelectJavascript.UseVisualStyleBackColor = true;
            this.btnSelectJavascript.Click += new System.EventHandler(this.btnSelectJavascript_Click);
            // 
            // lblFilename
            // 
            this.lblFilename.AutoSize = true;
            this.lblFilename.Location = new System.Drawing.Point(7, 20);
            this.lblFilename.Name = "lblFilename";
            this.lblFilename.Size = new System.Drawing.Size(34, 17);
            this.lblFilename.TabIndex = 14;
            this.lblFilename.Text = "[file]";
            // 
            // btnReloadPage
            // 
            this.btnReloadPage.Location = new System.Drawing.Point(7, 145);
            this.btnReloadPage.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnReloadPage.Name = "btnReloadPage";
            this.btnReloadPage.Size = new System.Drawing.Size(187, 41);
            this.btnReloadPage.TabIndex = 9;
            this.btnReloadPage.Text = "Reload javascript file";
            this.btnReloadPage.UseVisualStyleBackColor = true;
            this.btnReloadPage.Click += new System.EventHandler(this.BtnReloadPage_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(560, 7);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox1.Size = new System.Drawing.Size(313, 293);
            this.textBox1.TabIndex = 15;
            this.textBox1.TabStop = false;
            this.textBox1.Text = resources.GetString("textBox1.Text");
            // 
            // btnShowPage
            // 
            this.btnShowPage.Location = new System.Drawing.Point(915, 87);
            this.btnShowPage.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnShowPage.Name = "btnShowPage";
            this.btnShowPage.Size = new System.Drawing.Size(152, 41);
            this.btnShowPage.TabIndex = 16;
            this.btnShowPage.Text = "yoss online!";
            this.btnShowPage.UseVisualStyleBackColor = true;
            this.btnShowPage.Click += new System.EventHandler(this.BtnShowPage_Click);
            // 
            // btnDonate
            // 
            this.btnDonate.Location = new System.Drawing.Point(915, 149);
            this.btnDonate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDonate.Name = "btnDonate";
            this.btnDonate.Size = new System.Drawing.Size(152, 39);
            this.btnDonate.TabIndex = 17;
            this.btnDonate.Text = "Donate";
            this.btnDonate.UseVisualStyleBackColor = true;
            this.btnDonate.Visible = false;
            this.btnDonate.Click += new System.EventHandler(this.BtnDonate_Click);
            // 
            // chkBoxPauseScreensaver
            // 
            this.chkBoxPauseScreensaver.AutoSize = true;
            this.chkBoxPauseScreensaver.Location = new System.Drawing.Point(8, 110);
            this.chkBoxPauseScreensaver.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chkBoxPauseScreensaver.Name = "chkBoxPauseScreensaver";
            this.chkBoxPauseScreensaver.Size = new System.Drawing.Size(392, 21);
            this.chkBoxPauseScreensaver.TabIndex = 13;
            this.chkBoxPauseScreensaver.Text = "Pause screensaver (When watching a movie for example)";
            this.toolTipDonatedBadge.SetToolTip(this.chkBoxPauseScreensaver, "Sometimes the processor usage just aint enough to detect when computer is busy, s" +
        "o check this to pause screensaver. Resets automatically after 12 hours.");
            this.chkBoxPauseScreensaver.UseVisualStyleBackColor = true;
            this.chkBoxPauseScreensaver.CheckedChanged += new System.EventHandler(this.chkBoxPauseScreensaver_CheckedChanged);
            // 
            // pBoxDonatedBadge
            // 
            this.pBoxDonatedBadge.Image = global::FSS.Properties.Resources.donatedBadgeSmall;
            this.pBoxDonatedBadge.Location = new System.Drawing.Point(1023, 194);
            this.pBoxDonatedBadge.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pBoxDonatedBadge.Name = "pBoxDonatedBadge";
            this.pBoxDonatedBadge.Size = new System.Drawing.Size(43, 39);
            this.pBoxDonatedBadge.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pBoxDonatedBadge.TabIndex = 18;
            this.pBoxDonatedBadge.TabStop = false;
            this.toolTipDonatedBadge.SetToolTip(this.pBoxDonatedBadge, "Thank you for supporting future development of yoss!");
            this.pBoxDonatedBadge.Visible = false;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tpSettings);
            this.tabControl1.Controls.Add(this.tpJavascript);
            this.tabControl1.Location = new System.Drawing.Point(16, 15);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(892, 341);
            this.tabControl1.TabIndex = 19;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.TabControl1_SelectedIndexChanged);
            // 
            // tpSettings
            // 
            this.tpSettings.Controls.Add(this.chkBoxPauseScreensaver);
            this.tpSettings.Controls.Add(this.chkBoxStartWhenWindowsStarts);
            this.tpSettings.Controls.Add(this.label1);
            this.tpSettings.Controls.Add(this.numericUpDownMinutesBeforeStart);
            this.tpSettings.Controls.Add(this.label2);
            this.tpSettings.Controls.Add(this.label5);
            this.tpSettings.Controls.Add(this.label4);
            this.tpSettings.Controls.Add(this.numericUpDownProcessorUsage);
            this.tpSettings.Location = new System.Drawing.Point(4, 25);
            this.tpSettings.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tpSettings.Name = "tpSettings";
            this.tpSettings.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tpSettings.Size = new System.Drawing.Size(884, 312);
            this.tpSettings.TabIndex = 0;
            this.tpSettings.Text = "Settings";
            this.tpSettings.UseVisualStyleBackColor = true;
            // 
            // tpJavascript
            // 
            this.tpJavascript.Controls.Add(this.pBoxDownloadMore);
            this.tpJavascript.Controls.Add(this.groupBox1);
            this.tpJavascript.Controls.Add(this.cmboxSelectFile);
            this.tpJavascript.Controls.Add(this.textBox1);
            this.tpJavascript.Controls.Add(this.btnSelectJavascript);
            this.tpJavascript.Location = new System.Drawing.Point(4, 25);
            this.tpJavascript.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tpJavascript.Name = "tpJavascript";
            this.tpJavascript.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tpJavascript.Size = new System.Drawing.Size(884, 312);
            this.tpJavascript.TabIndex = 1;
            this.tpJavascript.Text = "Javascript";
            this.tpJavascript.UseVisualStyleBackColor = true;
            // 
            // pBoxDownloadMore
            // 
            this.pBoxDownloadMore.Image = global::FSS.Properties.Resources.moreOnline;
            this.pBoxDownloadMore.Location = new System.Drawing.Point(7, 52);
            this.pBoxDownloadMore.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pBoxDownloadMore.Name = "pBoxDownloadMore";
            this.pBoxDownloadMore.Size = new System.Drawing.Size(545, 50);
            this.pBoxDownloadMore.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pBoxDownloadMore.TabIndex = 20;
            this.pBoxDownloadMore.TabStop = false;
            this.pBoxDownloadMore.Click += new System.EventHandler(this.pBoxDownloadMore_Click);
            this.pBoxDownloadMore.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PBoxDownloadMore_MouseDown);
            this.pBoxDownloadMore.MouseEnter += new System.EventHandler(this.PBoxDownloadMore_MouseEnter);
            this.pBoxDownloadMore.MouseLeave += new System.EventHandler(this.PBoxDownloadMore_MouseLeave);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnReloadPage);
            this.groupBox1.Controls.Add(this.btnEditSource);
            this.groupBox1.Controls.Add(this.lblFileChanged);
            this.groupBox1.Controls.Add(this.lblFilename);
            this.groupBox1.Location = new System.Drawing.Point(11, 110);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(541, 192);
            this.groupBox1.TabIndex = 19;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Current javascript";
            // 
            // lblFileChanged
            // 
            this.lblFileChanged.AutoSize = true;
            this.lblFileChanged.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblFileChanged.Location = new System.Drawing.Point(7, 36);
            this.lblFileChanged.Name = "lblFileChanged";
            this.lblFileChanged.Size = new System.Drawing.Size(71, 17);
            this.lblFileChanged.TabIndex = 17;
            this.lblFileChanged.Text = "[changed]";
            // 
            // cmboxSelectFile
            // 
            this.cmboxSelectFile.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmboxSelectFile.FormattingEnabled = true;
            this.cmboxSelectFile.ItemHeight = 16;
            this.cmboxSelectFile.Location = new System.Drawing.Point(317, 7);
            this.cmboxSelectFile.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmboxSelectFile.Name = "cmboxSelectFile";
            this.cmboxSelectFile.Size = new System.Drawing.Size(233, 24);
            this.cmboxSelectFile.TabIndex = 18;
            this.cmboxSelectFile.Visible = false;
            this.cmboxSelectFile.SelectedIndexChanged += new System.EventHandler(this.CmboxSelectFile_SelectedIndexChanged);
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoScrollMargin = new System.Drawing.Size(0, 20);
            this.ClientSize = new System.Drawing.Size(1081, 431);
            this.ControlBox = false;
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.pBoxDonatedBadge);
            this.Controls.Add(this.btnDonate);
            this.Controls.Add(this.btnShowPage);
            this.Controls.Add(this.btnCloseScreenSaver);
            this.Controls.Add(this.btnAbout);
            this.Controls.Add(this.btnMinimize);
            this.Controls.Add(this.btnStartScreenSaver);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "SettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "yoss settings";
            this.TopMost = true;
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMinutesBeforeStart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownProcessorUsage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBoxDonatedBadge)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tpSettings.ResumeLayout(false);
            this.tpSettings.PerformLayout();
            this.tpJavascript.ResumeLayout(false);
            this.tpJavascript.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pBoxDownloadMore)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnEditSource;
        private System.Windows.Forms.CheckBox chkBoxStartWhenWindowsStarts;
        private System.Windows.Forms.NumericUpDown numericUpDownMinutesBeforeStart;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnStartScreenSaver;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Button btnAbout;
        private System.Windows.Forms.Button btnCloseScreenSaver;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numericUpDownProcessorUsage;
        private System.Windows.Forms.Button btnSelectJavascript;
        private System.Windows.Forms.Label lblFilename;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnReloadPage;
        private System.Windows.Forms.Button btnShowPage;
        private System.Windows.Forms.Button btnDonate;
        private System.Windows.Forms.PictureBox pBoxDonatedBadge;
        private System.Windows.Forms.ToolTip toolTipDonatedBadge;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tpSettings;
        private System.Windows.Forms.TabPage tpJavascript;
        private System.Windows.Forms.Label lblFileChanged;
        private System.Windows.Forms.ComboBox cmboxSelectFile;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chkBoxPauseScreensaver;
        private System.Windows.Forms.PictureBox pBoxDownloadMore;
    }
}