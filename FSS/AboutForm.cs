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
    public partial class AboutForm : Form
    {
        ScreenSaver ScreenSaverForm;

        public AboutForm(ScreenSaver ssf)
        {
            InitializeComponent();

            ScreenSaverForm = ssf;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnShowWelcomeScreen_Click(object sender, EventArgs e)
        {
            WelcomeForm welcomeForm = new WelcomeForm(ScreenSaverForm);
            welcomeForm.Show();
            welcomeForm.Activate(); // obs! Focus on the window, make sure it's shown in task bar.

            this.Close();
        }

        private void BtnOnline_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://app.madskullcreations.com/yoss");

            MessageBox.Show("The web page should open in a browser window. If not, please visit app.madskullcreations.com/yoss", ScreenSaver.friendlyAppName);
        }
    }
}
