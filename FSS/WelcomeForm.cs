using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FSS
{
    public partial class WelcomeForm : Form
    {
        protected ScreenSaver screenSaverForm;

        public WelcomeForm()
        {
            InitializeComponent();
        }
        public WelcomeForm(ScreenSaver ssf)
        {
            InitializeComponent();

            screenSaverForm = ssf;
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            screenSaverForm.ShowNotificationBalloonTip(true, ScreenSaver.friendlyAppName + @" is minimized into the system tray!", @"Please right-click it's icon to show the menu.");
            this.Close();
        }

        private void BtnShowSettings_Click(object sender, EventArgs e)
        {
            screenSaverForm.SetSState(States.Settings);
            this.Close();
        }

        private void CheckBoxDontShowAgain_CheckedChanged(object sender, EventArgs e)
        {
            bool dontShowAgain = checkBoxDontShowAgain.Checked;

            if (dontShowAgain)
            {
                screenSaverForm.SetShowWelcomeScreenAtStartup(0);
            }
            else
            {
                screenSaverForm.SetShowWelcomeScreenAtStartup(1);
            }
        }
    }
}
