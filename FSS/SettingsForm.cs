using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.IO;
using System.Diagnostics;
//using System.Reflection;
using Windows.Storage;

using Windows.Services.Store;
using System.Runtime.InteropServices;

namespace FSS
{
    public partial class SettingsForm : Form
    {
        ScreenSaver ScreenSaverForm;

        // I named the addon 9P9WSPB7JZQR_DONATE but the Store ID for the addon are 9MZ8C7S1CRC4.
        protected string StoreId_Donate = "9MZ8C7S1CRC4";

        protected string homeFolder = "";

        StoreContext context = null;
        StoreProduct product = null; // The donate addon.

        public SettingsForm(ScreenSaver ssf)
        {
            InitializeComponent();

#if DEBUG
            this.TopMost = false;
#endif

            ScreenSaverForm = ssf;

            chkBoxStartWhenWindowsStarts.Checked = ScreenSaverForm.startWhenWindowsStart;
            numericUpDownMinutesBeforeStart.Value = (int)(ScreenSaverForm.startScreenSaverAfterMilliSeconds / (60 * 1000));
            numericUpDownProcessorUsage.Value = (int)(ScreenSaverForm.maxProcessorLoad * 100);
            chkBoxPauseScreensaver.Checked = ScreenSaverForm.ScreenSaverIsPaused;
            tabControl1.SelectedIndex = this.ScreenSaverForm.SelectedTabInSettings;

            string fileName = ScreenSaverForm.JavascriptToRun;
            if (fileName == "")
                fileName = "[no file selected!]";
            lblFilename.Text = fileName;

            // NOTE: Removed since it is simply simpler to select a js-file with the file selector than a dropdown!
            //   <-Grundidén som kom bort var faktiskt att man skulle välja ut typ fem favvisar som den sedan skulle kunna slumpa mellan.
            // FillList();

            // NOTE: Reason it is removed is Microsoft does not allow donation-addons, an addon
            // should be actual functionality.
            // 
            // context = SetupStore();

            // We are not awaiting this since communication with the store might take some time.
            // FetchDonatedProduct();
        }

        public StoreContext SetupStore()
        {
            // Setup store context.
            // https://docs.microsoft.com/en-us/windows/uwp/monetize/in-app-purchases-and-trials#in-app-purchases-and-trials-using-the-windowsservicesstore-namespace
            //Windows.Services.Store
            StoreContext context = StoreContext.GetDefault();

            IInitializeWithWindow initWindow = (IInitializeWithWindow)(object)context;

            // Associate this window with windows store:
            // "pass the handle of the window that you want to be the owner for any modal dialogs 
            //    that are shown by StoreContext methods."
            initWindow.Initialize(System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle);

            return context;
        }

        protected async void FetchDonatedProduct()
        {
            StoreResult result = await FetchDonateAddonFromStore(context);

            if (result.Product != null)
            {
                product = result.Product;

                if(product.IsInUserCollection)
                {
                    pBoxDonatedBadge.Visible = true;
                }
            }
        }

        /**
         * Returns the Product for the donate addon, or ErrorMessage if any error happens.
         * 
         */
        public async Task<StoreResult> FetchDonateAddonFromStore(StoreContext context)
        {
            // Specify the kinds of add-ons to retrieve.
            string[] productKinds = { "Durable" };
            List<String> filterList = new List<string>(productKinds);

            // Specify the Store IDs of the products to retrieve.
            string[] storeIds = new string[] { StoreId_Donate };

            StoreProductQueryResult queryResult =
                await context.GetStoreProductsAsync(filterList, storeIds);

            StoreResult result = new StoreResult();

            if (queryResult.ExtendedError != null)
            {
                // The user may be offline or there might be some other server failure.
                result.ErrorMessage = $"ExtendedError: {queryResult.ExtendedError.Message}";
                return result;
            }

            foreach (KeyValuePair<string, StoreProduct> item in queryResult.Products)
            {
                // Access the Store info for the product.
                result.Product = item.Value;

                // There should be only one product, so the foreach are kind of unneccessary.
                return result;
            }

            // Some error happened at the store, it should always return the product/addon.
            result.ErrorMessage = "Unknown error. Please try again later.";
            return result;
        }

        // Fill list with all javascript files in the home folder.
        protected async void FillList()
        {
            cmboxSelectFile.Items.Clear();

            string homeFolder = await FetchHomeFolder();
            int selectedIndex = -1;

            foreach (string path in Directory.EnumerateFiles(homeFolder, "*.js"))
            {
                string name = Path.GetFileName(path);

                int index = cmboxSelectFile.Items.Add(name);
                
                if(ScreenSaver.javascriptToRun == path)
                {
                    selectedIndex = index;
                }
            }

            if(selectedIndex != -1)
                cmboxSelectFile.SelectedIndex = selectedIndex;

            // Works too, but gives a mountain of (interesting) data about each file, which we dont care about right now.
            /*DirectoryInfo di = new DirectoryInfo(homeFolder);
            foreach(FileInfo fi in di.EnumerateFiles("*.js"))
            {
                cmboxSelectFile.Items.Add(fi.Name);
            }*/
        }

        private void btnEditSource_Click(object sender, EventArgs e)
        {
            // string appPath = Path.GetDirectoryName(Application.ExecutablePath);
            // string pathToJs = Path.Combine(appPath, "javascript.js");

            // System.Diagnostics.Process.Start(ScreenSaverForm.JavascriptToRun);

            // FIX: We want to be sure user EDIT the file, as for a vanilla installation of windows
            // double clicking a js file means trying to run it with some script executer I dont care about.
            // 
            var pi = new ProcessStartInfo(ScreenSaverForm.JavascriptToRun)
            {
                Verb = "EDIT"
            };
            Process.Start(pi);
        }

        private void btnStartScreenSaver_Click(object sender, EventArgs e)
        {
            Close();
            ScreenSaverForm.SetSState(States.Running);
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            Close();
            ScreenSaverForm.SetSState(States.Minimized);
        }

        private void numericUpDownMinutesBeforeStart_ValueChanged(object sender, EventArgs e)
        {
            ScreenSaverForm.SetMinutesInRegistry((int)numericUpDownMinutesBeforeStart.Value);
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            ScreenSaverForm.SetMaxProcessorLoadInRegistry((int)numericUpDownProcessorUsage.Value);
        }

        private void chkBoxStartWhenWindowsStarts_CheckedChanged(object sender, EventArgs e)
        {
            bool startWhenWindowsStart = chkBoxStartWhenWindowsStarts.Checked;

            if(ScreenSaverForm.startWhenWindowsStart == startWhenWindowsStart)
            {
                // Since CheckedChanged triggers also when set during form creation.
                return;
            }

            ScreenSaverForm.SetStartupTask(startWhenWindowsStart);
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            AboutForm about = new AboutForm(ScreenSaverForm);
            about.ShowDialog();
        }

        private void btnCloseScreenSaver_Click(object sender, EventArgs e)
        {
            if (ScreenSaverForm.SetSState(States.Exiting) == true)
            {
                Close();
            }
        }

        private async void btnSelectJavascript_Click(object sender, EventArgs e)
        {
            OpenFileDialog fileDialog = new OpenFileDialog();

            fileDialog.CheckFileExists = true;
            fileDialog.CheckPathExists = true;
            fileDialog.DefaultExt = ".js";
            fileDialog.Filter = "Javascript files (*.js)|*.js";
            fileDialog.Title = "Select javascript file";

            fileDialog.InitialDirectory = await FetchHomeFolder();

            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                lblFilename.Text = fileDialog.FileName;
                ScreenSaverForm.JavascriptToRun = fileDialog.FileName;
            }
        }

        protected async Task<string> FetchHomeFolder()
        {
            // Fixed 18/7; I shipped it with 'jonle' as username... Fantastic.
            //  return @"C:\Users\jonle\Documents\" + ScreenSaver.appName;

            StorageFolder ourFolder = await ScreenSaver.FetchDocumentsPathAsync();
            //StorageFolder docsFolder = KnownFolders.DocumentsLibrary;
            //StorageFolder ourFolder = await docsFolder.CreateFolderAsync(ScreenSaver.appName, CreationCollisionOption.OpenIfExists);

            homeFolder = ourFolder.Path;

            return homeFolder;
        }

        private void BtnReloadPage_Click(object sender, EventArgs e)
        {
            ScreenSaverForm.JavascriptToRun = ScreenSaverForm.JavascriptToRun;
        }

        private void BtnShowPage_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://app.madskullcreations.com/yoss");

            MessageBox.Show(this, "The web page should open in a browser window. If not, please visit app.madskullcreations.com/yoss", ScreenSaver.friendlyAppName);
        }

        private void BtnDonate_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://app.madskullcreations.com/yoss_donate");

            Close();
            ScreenSaverForm.SetSState(States.Minimized);

            // DonateForm dform = new DonateForm(this);
            // dform.ShowDialog();
        }

        private delegate void SafeCallDelegateDateTime(DateTime dt);
        private delegate void SafeCallDelegateString(string filename);
        
        public void UpdateFileChangedLabel(DateTime dt)
        {
            if (this.InvokeRequired)
            {
                var d = new SafeCallDelegateDateTime(UpdateFileChangedLabel);
                Invoke(d, new object[] {dt});
            }
            else
            {
                lblFileChanged.Text = "File changed: " + dt.ToShortDateString() + " " + dt.ToShortTimeString();
            }
        }
        public void UpdateFilenameLabel(string filename)
        {
            if (this.InvokeRequired)
            {
                var d = new SafeCallDelegateString(UpdateFilenameLabel);
                Invoke(d, new object[] { filename });
            }
            else
            {
                lblFilename.Text = filename;
            }
        }

        private void CmboxSelectFile_SelectedIndexChanged(object sender, EventArgs e)
        {
            string filename = (string)((ComboBox)sender).SelectedItem;

            ScreenSaverForm.JavascriptToRun = homeFolder + @"\" + filename;
        }

        private void chkBoxPauseScreensaver_CheckedChanged(object sender, EventArgs e)
        {
            this.ScreenSaverForm.ScreenSaverIsPaused = chkBoxPauseScreensaver.Checked;
        }

        private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.ScreenSaverForm.SelectedTabInSettings = tabControl1.SelectedIndex;
        }

        private void pBoxDownloadMore_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://app.madskullcreations.com/forum");
        }

        private void PBoxDownloadMore_MouseEnter(object sender, EventArgs e)
        {
            pBoxDownloadMore.Image = Properties.Resources.moreOnline_hilite;
            pBoxDownloadMore.Invalidate();
        }

        private void PBoxDownloadMore_MouseLeave(object sender, EventArgs e)
        {
            pBoxDownloadMore.Image = Properties.Resources.moreOnline;
            pBoxDownloadMore.Invalidate();
        }

        private void PBoxDownloadMore_MouseDown(object sender, MouseEventArgs e)
        {
            pBoxDownloadMore.Image = Properties.Resources.moreOnline_pressed;
            pBoxDownloadMore.Invalidate();
        }
    }
}
