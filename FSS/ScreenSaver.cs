using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using CefSharp.WinForms;
using CefSharp;
using System.IO;
using Microsoft.Win32;
using System.Diagnostics;
using Windows.ApplicationModel;
using Windows.Storage;
using Windows.ApplicationModel.Activation;
using CefSharp.Handler;
using System.Management;
using System.Reflection;
using Windows.ApplicationModel.Contacts;

namespace FSS
{
    // Stuff used:
    // https://www.c-sharpcorner.com/UploadFile/f9f215/how-to-minimize-your-application-to-system-tray-in-C-Sharp/
    // https://github.com/gmamaladze/globalmousekeyhook
    // https://docs.microsoft.com/en-us/dotnet/framework/winforms/controls/how-to-make-thread-safe-calls-to-windows-forms-controls
    // https://github.com/cefsharp/CefSharp
    // 
    // Various sources for getting the loading of local files to work:
    //  OLD VERSION: https://thechriskent.com/2014/04/21/use-local-files-in-cefsharp/
    //  https://stackoverflow.com/questions/28697613/working-with-locally-built-web-page-in-cefsharp
    //  https://stackoverflow.com/questions/28697613/working-with-locally-built-web-page-in-cefsharp/47805353#47805353
    //  https://github.com/cefsharp/CefSharp/blob/ce38ed81f07213d4f9ae13c154801f82779e3818/CefSharp/CefCustomScheme.cs
    //  https://bbonczek.github.io/jekyll/update/2018/04/24/serve-content-in-cef-without-http-server.html
    //
    // Start when windows starts:
    //  https://stackoverflow.com/questions/674628/how-do-i-set-a-program-to-launch-at-startup
    // 
    // Installer: 
    // https://marketplace.visualstudio.com/items?itemName=visualstudioclient.MicrosoftVisualStudio2017InstallerProjects
    // https://docs.microsoft.com/en-us/windows/uwp/porting/desktop-to-uwp-packaging-dot-net
    //
    // Cefsharp:
    // https://magpcss.org/ceforum/viewtopic.php?f=6&t=16135

    // TODO: https://docs.microsoft.com/en-us/windows/uwp/porting/desktop-to-uwp-prepare
    //  <-Specifikt: Läs inte in filer från Current Working Directory, det kanske inte fungerar.. Förstår inte exakt vad de menar.

    // How to create the icon file. I used IrfanView to save the image in the .ico format.
    // http://csharphelper.com/blog/2016/05/give-an-application-beautiful-icons-in-c/#creating_an_icon_file

    // NOTE: Se projektet WappPackagingProject, och guiden https://docs.microsoft.com/en-us/windows/uwp/porting/desktop-to-uwp-packaging-dot-net
    // 
    // Right-click your project name in Solution Explorer and choose Store->Associate App with the Store.
    //  Once that is done, select Store->Create App Packages.
    //  This will, after some initial fiddling, start the Windows App Certification Kit, which is creating a big heap
    //  of more work for you. :-) 
    //
    // About the Package.appxmanifest and the automatic image creation:
    //   It's not always working, generating images larger than allowed. The solution is to manually decrease the file size, 
    //   they are png, so create a "Indexed color" version replacing the file. I guess decreasing the resolution is not an option.
    // 
    // Måste fixas: 
    //      File libcef.dll contains a reference to a "Launch Process" related API kernel32.dll!CreateProcessA
    //      File Fancy Screen Saver\FSS.exe contains a reference to a "Launch Process" related API System.Diagnostics.Process.Start
    //      ...mfl! Det är 10 olika sådana här fel. 

    // During development and testing: 
    //   "Sideload apps" must be enabled in windows 10 settings, 'For developers' section in 'Update & Security'.
    // Funkade inte, men innehåller mer läsvärt:
    //  https://stackoverflow.com/questions/23812471/installing-appx-without-trusted-certificate

    public enum States
    {
        None,
        Settings,       // Starting application from start menu, and from system tray.
        Minimized,      // Minimized into system tray, sullenly waiting for an opportunity to popup.
        Running,        // Screen saver running
        Exiting
    }

    public partial class ScreenSaver : Form
    {
        // protected SensEvents SensEvents = new SensEvents();

        protected System.Timers.Timer aTimer;
        protected System.Timers.Timer bTimer;

        private delegate void SafeCallDelegate();
        private delegate void delegateErrorInJavascript(string s);
        private delegate void delegateHideControlBox(bool b);
        private delegate void delegateMinimizeOnMouseMove(int i);

        protected States State = States.None;

        // Access denied.
        //protected string regPath = "HKEY_LOCAL_MACHINE\\Software\\MadskullCreations\\";

        // Nice to know about apps installed through windows store: (.appxbundle)
        // The app gets sandboxed, and windows give the app read-access to the registry, 
        // however any attempt to write to the registry gets written to some registry file local to the app.
        // The app can't see any difference. But you might get confused since the values don't show up
        // in the real registry.
        // 
        protected string regPath = "HKEY_CURRENT_USER\\Software\\MadskullCreations\\";
        public static string appName = "YourOwnScreenSaver";
        public static string friendlyAppName = "Your Own Screen Saver";

        public double startScreenSaverAfterMilliSeconds = 1000 * 60 * 5;
        public bool startWhenWindowsStart = true;
        public double maxProcessorLoad = 0.3;
        public static string javascriptToRun = "";
        public string MessageToShowOnNextMinimize = null; // Instead of the default message, this will be shown, once.
        public int SelectedTabInSettings = 0;   // Remembers last active tab in settings form for convenience.
        public string installationPath = null;      
        public string installationFSSPath = null;   // The 'Fancy Screen Saver' sub folder.

        // Path to installation folder, f.ex. C:\Program Files\WindowsApps\48472MadskullCreations.YourOwnScreenSaver_1.1.6.0_x86__syyyn8ad5a8mw
        protected StorageFolder installationFolder = null;
        protected StorageFolder installationFSSFolder = null; // The 'Fancy Screen Saver' sub folder.

        protected int showNotificationCount = 0;        // Increase on each show, and after 3 times it is no longer shown.
        protected bool computerIsLocked = true;        // Set to true when it is locked, so we dont boot up the screen saver in lock mode.

        protected ChromiumWebBrowser browser = null;
        protected string urlToLoad = "app://local/index.html";
        protected bool browserSetupDone = false;

        protected bool screenSaverIsPaused = false;
        protected DateTime dtGotPaused = DateTime.MinValue; // It un-pauses after 12 hours.

        protected bool controlBoxShouldHide = false;
        protected bool controlBoxVisible = true;
        protected double hideControlBoxAfterMilliSeconds = 1000 * 3;

        protected bool mouseShouldHide = false;
        protected bool mouseVisible = true;
        protected double hideMouseAfterMilliSeconds = 1000 * 3;
        protected bool minimizeOnKeyboard = false;
        protected int minimumMouseMoveToMinimize = -1;   // -1 means don't minimize on mouse move.

        protected Point lastMousePosition = new Point(0, 0);
        protected DateTime lastStateChange = DateTime.MinValue; // Good to know when screensaver got into fullscreen or minimized. 

        // List of most performance counters:
        //  https://docs.microsoft.com/en-us/dotnet/framework/debug-trace-profile/performance-counters?view=netframework-4.8
        // Computer System Hardware Classes:
        //  https://docs.microsoft.com/sv-se/windows/win32/cimwin32prov/computer-system-hardware-classes
        // https://stackoverflow.com/questions/278071/how-to-get-the-cpu-usage-in-c
        // 
        protected PerformanceCounter cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
        protected int wannaStartCount = 0;
        protected double processorLoadAverage = 0.5; // Working up or down from 50%. 
        protected int happyStartCount = 0; // Number of times the screensaver has started on the users computer.
        protected int showWelcomeScreenAtStartup = 1;

        protected SettingsForm settingsForm;
        protected WelcomeForm welcomeForm;

        protected Boolean MaximizeInDebug = true; // false if you want the window "normal". In normal window state, the devconsole is visible, so set MaximizeInDebug to false if you need the deconsole.

        protected static ScreenSaver theSnigelton = null;

        /*static void OnSensLogonEvent(object sender, SensLogonEventArgs e)
        {
            String date = DateTime.Now.ToString("M/d/yyyy hh:mm:ss tt");
            Console.WriteLine("Type:" + e.Type + ", UserName:" + e.UserName + ", SessionId:" + e.SessionId + ", Date :" + date);
        }*/

        jsYossContacts yc = new jsYossContacts();

        public static ScreenSaver GetInstance()
        {
            if (theSnigelton == null)
            {
                theSnigelton = new ScreenSaver();
            }

            return theSnigelton;
        }

        /**
         * Constructor.
         */
        private ScreenSaver()
        {
            InitializeComponent();

            FetchInstallationFolder();

            // SensEvents.LogonEvent += OnSensLogonEvent;

            // When starting for the first time these values don't yet exist, so create them.
            CreateRegistryEntry();

            FetchSettingsFromRegistry();

            // Increase number of app-starts each time the app starts.
            IncreaseHappyStartCount();
#if DEBUG
            this.TopMost = false;
            this.WindowState = FormWindowState.Minimized;
#else
            // The app has no uwp-identity in debug mode, so this fails.
            SetupUserFolder();
            FetchStartupValue();

            // App starts minimized with State set to None, then immediately enter States.Minimized.
            // Reason WindowState is set to Minimized from start is to avoid the window to popup momentarily
            // during windows startup and then disappear.
            // NOTE: The javascripts window.onresize() event is pretty important to detect size changes of
            // the browser window! 
            // 
            this.TopMost = true;
            this.WindowState = FormWindowState.Minimized;

            this.lblMessage.Visible = false;
#endif

            // Upgrading cefsharp:
            // https://github.com/cefsharp/CefSharp/issues/2990
            CefSharpSettings.LegacyJavascriptBindingEnabled = true;
            CefSharpSettings.WcfEnabled = true;

            // Let me handle the shutdown, the automatics does not work anyway.
            // https://github.com/cefsharp/CefSharp/issues/820
            CefSharpSettings.ShutdownOnExit = false;

            // browser = new ChromiumWebBrowser("www.google.com");
            browser = new ChromiumWebBrowser(urlToLoad);

            // We want to see what keys are pressed, and the browser steal focus and all smart ways to get it,
            // so use the keyboard handler to get it. (So we can minimize on key down)
            yossKeyboardHandler daKeyboardHandler = new yossKeyboardHandler(this);
            browser.KeyboardHandler = daKeyboardHandler;

            // Add our file loader for the javascript to call. (NOTE: No, it is not used for anything yet, but kept because it works.)
            jsYossGeneral fl = new jsYossGeneral();
            //jsYossContacts yc = new jsYossContacts();
            // fl.getHomeDirectoryFiles("*.html|*.txt");
            // fl.getFralla("Hej", 12);
            // fl.setFilePath("/");
            // string le = fl.LastError;
            //fl.SaveAsFile("murvlars anamma", "Murvlars.txt");
            // string content = fl.loadUserJavascript();

            browser.JavascriptObjectRepository.Register(
                "jsYossGeneral", 
                fl, 
                isAsync: false, 
                options: BindingOptions.DefaultBinder);

            browser.JavascriptObjectRepository.Register(
                "jsYossContacts",
                yc,
                isAsync: false,
                options: BindingOptions.DefaultBinder);

            // We want to be in control of the right click menu, i.e disable it.
            browser.MenuHandler = new yossContextMenuHandler();

            daPanel.Controls.Add(browser);

            // NOTE: This is fixing a bug in the chromium browser, if its parent window are not shown briefly/codewise, some events does not happen
            // as it appear, resulting in the page not loading as expected.
            // NOTE: This eventually triggers the ScreenSaver_Shown(), which minimizes the app.
            // 
            this.Show();

            // This is an attempt to make sure all browser setup have happened in case any event happens early in the middle
            // of this code running.
            browserSetupDone = true;

            // The timer checks every second. 
            aTimer = new System.Timers.Timer();
            aTimer.Elapsed += ATimer_Elapsed;
            aTimer.Interval = 1000;
            aTimer.Enabled = true;

            // The timer checks five times a second. 
            bTimer = new System.Timers.Timer();
            bTimer.Elapsed += BTimer_Elapsed;
            bTimer.Interval = 200;
            bTimer.Enabled = true;

            // First value are always 0.0, so get rid of it.
            cpuCounter.NextValue();

            SetupFileEvents();

            // Crash me!
            //int b = 0;
            //int a = 3 / b;
            //NestedRoutine1(true);

            VariousTests();
        }

        #region CrashTests
        // Crash me with a good fat juicy exception!!
        // https://docs.microsoft.com/en-us/dotnet/api/system.exception.data?view=netframework-4.8
        /*public static void NestedRoutine1(bool displayDetails)
        {
            try
            {
                NestedRoutine2(displayDetails);
            }
            catch (Exception e)
            {
                e.Data["ExtraInfo"] = "Information from NestedRoutine1.";
                e.Data.Add("MoreExtraInfo", "More information from NestedRoutine1.");
                throw;
            }
        }
        public static void NestedRoutine2(bool displayDetails)
        {
            Exception e = new Exception("This statement is the original exception message.");
            if (displayDetails)
            {
                string s = "Information from NestedRoutine2.";
                int i = -903;
                DateTime dt = DateTime.Now;
                e.Data.Add("stringInfo", s);
                e.Data["IntInfo"] = i;
                e.Data["DateTimeInfo"] = dt;
            }
            throw e;
        }*/
        #endregion

        public bool ScreenSaverIsPaused
        {
            get
            {
                return screenSaverIsPaused;
            }
            set
            {
                screenSaverIsPaused = value;

                menuItemPauseScreensaver.Checked = screenSaverIsPaused;

                string path = installationFSSFolder.Path;

                if (screenSaverIsPaused)
                {
                    dtGotPaused = DateTime.Now;

                    notifyIcon1.Icon = new Icon(path + "\\icon_paused.ico");
                    notifyIcon1.Text = friendlyAppName + " is paused";
                }
                else
                {
                    notifyIcon1.Icon = new Icon(path + "\\icon2.ico");
                    notifyIcon1.Text = friendlyAppName;
                }
            }
        }
        /**
         * Setter which also save the value to the registry, and update value in jsFileLoader.
         * It also reload the page in cefsharp so user can see the new screen saver immediately.
         */
        public string JavascriptToRun
        {
            set
            {
                javascriptToRun = value;

                string keyName = regPath + appName;
                Registry.SetValue(keyName, "selectedJavascriptFileName", javascriptToRun);

                // jsFileLoader.userJavascriptFilePath = javascriptToRun;

                ReloadPage();
            }
            get
            {
                return javascriptToRun;
            }
        }
        public bool ComputerIsLocked
        {
            get
            {
                return computerIsLocked;
            }
            set
            {
                computerIsLocked = value;

                // If screen saver is running and user locks, we should minimize.
                if (computerIsLocked && State == States.Running)
                {
                    // Don't show balloon now, it pops up on the lock screen and looks buggy.
                    TransitIntoMinimized(false);
                }
            }
        }

        /**
         * Reload the browser's page, ignoring cache to make sure an updated js-file gets loaded.
         * 
         */
        protected void ReloadPage()
        {
            // The IsBrowserInitialized check is to make sure we don't create additional exceptions when an exception happen
            // and we write it to the errors.txt file, thereby triggering a file changed event. :P
            // (Also it's just good practice to ask the browser politely)
            // 
            if (browserSetupDone && browser != null && browser.IsBrowserInitialized)
            {
                // Removed: I believe this might be the case of ThrowExceptionIfBrowserNotInitialized being thrown
                // on some computers: First I lazily call Load(), then I call Reload() immediately.
                // I don't need to call Load(), since the url has not changed!
                // (Also, the urlToLoad currently NEVER changes!)
                // 
                //browser.Load(urlToLoad);

                // The browser cache do not reload the javascript, so we must force it.
                // https://magpcss.org/ceforum/viewtopic.php?f=7&t=293
                // 
                browser.Reload(true);
            }

            UpdateJavascriptFileChangeDate();
        }

        protected void UpdateJavascriptFileChangeDate()
        {
            if (State == States.Settings)
            {
                if (File.Exists(javascriptToRun))
                {
                    DateTime dt = File.GetLastWriteTime(javascriptToRun);

                    settingsForm.UpdateFileChangedLabel(dt);
                    settingsForm.UpdateFilenameLabel(javascriptToRun);
                }
            }
        }

        /**
         * Create the folder YourOwnScreenSaver in user's Documents folder and copy the .js files from app installation folder to it,
         * so the user can see and edit the files as he/she wishes.
         * 
         * NOTE: Only called in release mode.
         * NOTE 2: !! You MUST include every .js file you want to have in the release into the vs project Fancy Screen Saver !!
         */
        protected async void SetupUserFolder()
        {
            // https://docs.microsoft.com/en-us/uwp/api/windows.storage.knownfolders.documentslibrary#Windows_Storage_KnownFolders_DocumentsLibrary
            // https://docs.microsoft.com/sv-se/windows/uwp/files/file-access-permissions
            // https://docs.microsoft.com/sv-se/windows/uwp/packaging/app-capability-declarations
            // https://docs.microsoft.com/en-us/windows/uwp/files/quickstart-reading-and-writing-files

            // Setup done each time application starts:
            // 1. Make sure the folder exists. 
            // 2. Copy every *.js file from the application folder, if it does not already exist.
            // 3. Copy every img*.jpg in the same way.

            StorageFolder ourFolder = await FetchDocumentsPathAsync();

            // Good for debugging a 'released' package. 
            // (I can't debug this piece of code because the call to KnownFolders.DocumentsLibrary crashes with the 
            //  fantastic error message 'Value does not fall within the expected range.', and googling it just gives nothing.)
            // 
            //string pathToDocs = @"C:\\yoss\tomten.txt";
            //System.IO.StreamWriter objWriter = new System.IO.StreamWriter(pathToDocs, true);
            //objWriter.Write("Tomtar. " + fssFolder.Path + Environment.NewLine);

            string[] patterns = new string[] { "*.js", "img*.jpg" };

            foreach (string pattern in patterns)
            {
                foreach (string path in Directory.EnumerateFiles(installationFSSFolder.Path, pattern))
                {
                    string name = Path.GetFileName(path);

                    //objWriter.Write("Fil: " + name + Environment.NewLine);

                    StorageFile daFile = await installationFSSFolder.GetFileAsync(name);

                    try
                    {
                        await daFile.CopyAsync(ourFolder, name, NameCollisionOption.FailIfExists);
                    }
                    catch (Exception)
                    {
                        // Do nothing, file already copied earlier. (Don't replace it, user might have edited it!)
                    }
                }
            }

            //objWriter.Close();

            if (JavascriptToRun == "")
            {
                // Not set, so set to the default javascript filename and location.
                JavascriptToRun = ourFolder.Path + @"\javascript.js";
            }
        }

        protected async void FetchInstallationFolder()
        {
            try
            {
                installationFolder = Package.Current.InstalledLocation;
                //StorageFolder appFolder = Windows.Storage.ApplicationData.Current.LocalFolder;

                // NOTE: Since the project name is "Fancy Screen Saver" its sub-folder gets that name too.
                // The installation path can be something like this: 
                //    C:\Program Files\WindowsApps\48472MadskullCreations.YourOwnScreenSaver_1.1.6.0_x86__syyyn8ad5a8mw
                // 
                installationFSSFolder = await installationFolder.GetFolderAsync("Fancy Screen Saver");
                //StorageFile jsFile = await fssFolder.GetFileAsync("javascript.js");
                //fssFolder.GetFilesAsync(Windows.Storage.Search.CommonFileQuery.)
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        /**
         * Returns a StorageFolder with a path to ../Documents/YourOwnScreenSaver/
         * Create the folder YourOwnScreenSaver if it does not exist.
         * 
         * Note: StorageFolder.Path gives the path as a string.
         * Note: Also create the cache folder if it does not exists.
         */
        public static async Task<StorageFolder> FetchDocumentsPathAsync()
        {
            StorageFolder docsFolder = KnownFolders.DocumentsLibrary;
            StorageFolder ourFolder = await docsFolder.CreateFolderAsync(ScreenSaver.appName, CreationCollisionOption.OpenIfExists);

            // Make sure the cache folder exists as well. (Do not await its construction though)
            _ = ourFolder.CreateFolderAsync("cache", CreationCollisionOption.OpenIfExists);

            return ourFolder;
        }

        /// <summary>
        /// Show balloon tip at the notification area. (bottom-left corner of screen)
        /// </summary>
        public void ShowNotificationBalloonTip(bool showNotification, string tipTitle = "", string tipText = "")
        {
            // Always show specific messages, but the standard minimize-message is only shown three times.
            if(MessageToShowOnNextMinimize != null)
            {
                tipTitle = MessageToShowOnNextMinimize;
                MessageToShowOnNextMinimize = null;
            }
            else if (showNotification && showNotificationCount < 3)
            {
                tipTitle = friendlyAppName + " got minimized";
            }

            if(tipTitle != "")
            {
                notifyIcon1.BalloonTipTitle = tipTitle;

                // Otherwise an exception ...cannot be empty.
                if(tipText != "")
                    notifyIcon1.BalloonTipText = tipText;

                notifyIcon1.ShowBalloonTip(1000);
                showNotificationCount++;
            }
        }

        /**
         * Tries to transit from current state into the newState, if the transition are allowed.
         * Returns false if the transition is not allowed or cancelled for any reason.
         * Returns true if the transition happened.
         */
        public bool SetSState(States newState)
        {
            bool result = false;

            switch (State)
            {
                case States.None:
                    // App has just started. It can transit into any state.
                    if (newState == States.Running)
                    {
                        result = TransitIntoRunning();
                    }
                    else if (newState == States.Settings)
                    {
                        result = TransitIntoSettings();
                    }
                    else if (newState == States.Minimized)
                    {
                        // Better to see it flash by when starting for the first time. (people seem to forget where it gets minimized, and assume its broken.)
                        result = TransitIntoMinimized();
                    }
                    break;
                case States.Minimized:
                    // App is minimized. It can go fullscreen or open its setting-screen.
                    if (newState == States.Running)
                    {
                        result = TransitIntoRunning();
                    }
                    else if (newState == States.Settings)
                    {
                        result = TransitIntoSettings();
                    }
                    else if (newState == States.Exiting)
                    {
                        result = TransitIntoExiting();
                    }
                    break;
                case States.Settings:
                    // From settings it can minimize, go fullscreen or close the screen saver app.
                    if (newState == States.Running)
                    {
                        result = TransitIntoRunning();
                    }
                    else if (newState == States.Minimized)
                    {
                        result = TransitIntoMinimized();
                    }
                    else if (newState == States.Exiting)
                    {
                        result = TransitIntoExiting();
                    }
                    break;
                case States.Running:
                    // From fullscreen it can minimize or show settings.
                    if (newState == States.Settings)
                    {
                        result = TransitIntoSettings();
                    }
                    else if (newState == States.Minimized)
                    {
                        result = TransitIntoMinimized();
                    }
                    else if (newState == States.Exiting)
                    {
                        result = TransitIntoExiting();
                    }
                    break;
            }

            SetMessage(State.ToString());

            if(result)
            {
                lastStateChange = DateTime.Now;
            }

            return result;
        }

        protected bool TransitIntoMinimized(bool showNotification = true)
        {
            // Change WindowState, then hide it.
            //this.WindowState = FormWindowState.Minimized;
            Hide();

            notifyIcon1.Visible = true;

            ShowNotificationBalloonTip(showNotification);

            //this.ShowInTaskbar = false;

            State = States.Minimized;
            return true;
        }

        protected bool TransitIntoRunning()
        {
            // Reload page to start/restart the screensaver code.
            // Fixed: Main reason for doing this is; if we come from settings form, the page has not been loaded properly.
            //       It seem to be a bug in browser, it need it's parent window to be visible, if only for a brief period.
            //browser.Load("app://local/index.html");

            // Note: ScreenSaver_Resize() would stop showing the screen saver window unless we change state first.
            State = States.Running;

            // Note: Important to show the window before changing WindowState.
            this.Show();
#if DEBUG
            if (MaximizeInDebug)
            {
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;

                // It messes with the fullscreen so show only in normal window state.
                browser.ShowDevTools();
            }
#else
            this.WindowState = FormWindowState.Maximized;
#endif

            // Make sure the browser get a focus message, so the javascript can resume running.
            browser.Focus();

            notifyIcon1.Visible = false;
            return true;
        }
        protected bool TransitIntoSettings()
        {
            // Change WindowState, then hide it.
            //this.WindowState = FormWindowState.Minimized;
            Hide();

            settingsForm = new SettingsForm(this);
            settingsForm.Show();
            settingsForm.Activate(); // obs! Focus on the window, make sure it's shown in task bar.

            notifyIcon1.Visible = false;

            State = States.Settings;

            UpdateJavascriptFileChangeDate();

            return true;
        }
        protected bool TransitIntoExiting()
        {
            var confirmResult = MessageBox.Show("Are you sure? You can minimize to system tray if you want to keep the screensaver in the background.", "Click Yes to quit", MessageBoxButtons.YesNo);

            if (confirmResult != DialogResult.Yes)
            {
                return false;
            }

            // Hide the windows since shutting down cef takes some seconds. Looks nicer this way.
            if(State == States.Settings)
            {
                settingsForm.Hide();
            }

            this.Hide();

            State = States.Exiting;

            //ShutdownCef();
            this.Close();

            return true;
        }

        protected void GetComponent(string hwClass, string syntax)
        {
            ManagementObjectSearcher mos = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM " + hwClass);
            foreach(ManagementObject mo in mos.Get())
            {
                Console.WriteLine(syntax + ": " + Convert.ToString(mo[syntax]));
            }
        }

        protected void VariousTests()
        {
            return;

            // video tests
            Win32_VideoController.AcceleratorCapabilities();
            Win32_VideoController.AdapterCompatibility();
            Win32_VideoController.AdapterDACType();
            Win32_VideoController.AdapterRAM();
            Win32_VideoController.Availability();
            Win32_VideoController.CapabilityDescriptions();
            Win32_VideoController.Caption();
            Win32_VideoController.ColorTableEntries();
            Win32_VideoController.CurrentBitsPerPixel();
            Win32_VideoController.CurrentHorizontalResolution();
            Win32_VideoController.CurrentNumberOfColors();
            Win32_VideoController.CurrentRefreshRate();
            Win32_VideoController.Description();
            Win32_VideoController.PowerManagementCapabilities();
            Win32_VideoController.Status();
            Win32_VideoController.StatusInfo();
            Win32_VideoController.VideoProcessor();

            // Krashar med access denied:
            // MSAcpi_ThermalZoneTemperature.CurrentTemperature();

            PerformanceCounterCategory[] Array = PerformanceCounterCategory.GetCategories();
            for (int i = 0; i < Array.Length; i++)
            {
                Console.Out.WriteLine("{0}. Name={1} Help={2}", i, Array[i].CategoryName, Array[i].CategoryHelp);

                // Det här kraschar väldigt fort.. och struntar i min catch, bara avslutar.
                /*PerformanceCounter[] pcArr = Array[i].GetCounters();
                for (int j = 0; j < pcArr.Length; j++)
                {
                    try
                    {
                        string catName = pcArr[j].CategoryName;
                        string countName = pcArr[j].CounterName;
                        string raw = pcArr[j].RawValue.ToString();

                        Console.Out.WriteLine("*--> {0}. Name={1} Help={2} Raw={3}", j, catName, countName, raw);
                    }
                    catch(Exception)
                    {
                        // go on, happens a lot.
                    }
                }*/
            }

            //System.Runtime.InteropServices.WindowsRuntime.WindowsRuntimeBuffer
            //System.ServiceProcess
            //Windows.ApplicationModel.Background
            //Windows.ApplicationModel.Background.SystemTriggerType.UserAway

            /*
            // Skicka med parametrar till en clickonce app.
            // https://robindotnet.wordpress.com/2010/03/21/how-to-pass-arguments-to-an-offline-clickonce-application/
            AppDomain d = AppDomain.CurrentDomain;
            AppDomainSetup ass = d.SetupInformation;

            if (ass.ActivationArguments != null)
            {
                string[] strArr = AppDomain.CurrentDomain.SetupInformation.ActivationArguments.ActivationData;
            }

            // Anropa med parametrar:
            string shortcutPath = " ";
            string argsToPass = @"/m";
            System.Diagnostics.Process.Start(shortcutPath, argsToPass);*/

            // Not failing, but completely ignored. (when installed from a .appxbundle)
            // If you compile and run locally it works though.
            // 
            /*
            // Fetch the Startup folder. (in an attempt to create a shortcut to the app)
            // C:\Users\username\AppData\Roaming\Microsoft\Windows\Start Menu\Programs\Startup
            string Startup = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
            MessageBox.Show("Startup: " + Startup);

            System.IO.StreamWriter objWriter = new System.IO.StreamWriter(Startup + @"\tomten.txt");
            objWriter.Write("Message: " + "knorr");
            objWriter.Close();
            */

            // ProcessStartInfo info = new ProcessStartInfo();
            // info
            // Process process = new Process();
            //process
        }

        // Some stuff cry when called/tested from the constructor. Try it here instead.
        protected void TestStuffAtStartupButNotInConstructor()
        {
            // No awaiting here! Let it do its work.
            //yc.bumpContacts();
        }

        /**
         * Listen for file changes in the users Documents\YourOwnScreenSaver folder.
         * 
         * https://jeremylindsayni.wordpress.com/2016/04/10/how-to-use-the-filesystemwatcher-in-c-to-report-file-changes-on-disk/
         */
        protected void SetupFileEvents()
        {
            FileSystemWatcher fsw = new FileSystemWatcher();
            fsw.Changed += Files_Changed;
            fsw.Created += Files_Created;
            fsw.Deleted += Files_Deleted;
            fsw.Renamed += Files_Renamed;
            // TODO: created, deleted, renamed - kan jag använda för att uppdatera listan i settings.

            fsw.Path = yossSchemeHandler.PathToDocs;
            fsw.EnableRaisingEvents = true;
        }

        /**
         * If the current javascript gets renamed, we update to the new name here automatically.
         * 
         * Called once, e contains old name and new name.
         */
        private void Files_Renamed(object sender, RenamedEventArgs e)
        {
            if(e.OldFullPath == javascriptToRun)
            {
                JavascriptToRun = e.FullPath;
            }
        }

        /**
         * If the file destroyed is the current javascript, screensaver uses the default screensaver, and make sure it exists by copying it
         * to the users folder again.
         * 
         * A file deletion call this once.
         */
        private void Files_Deleted(object sender, FileSystemEventArgs e)
        {
            if(e.FullPath == javascriptToRun)
            {
                // Default to the standard screensaver, make sure the file exists.
                JavascriptToRun = "";

#if !DEBUG
                // Can only happen in release mode.
                SetupUserFolder();
#endif

                MessageBox.Show(this, "The current javascript file got deleted. The screensaver will use the default file javascript.js. It will also re-create the file javascript.js if it was deleted.", ScreenSaver.friendlyAppName);
            }
        }

        /**
         * A file was created. 
         * 
         * Called once.
         */
        private void Files_Created(object sender, FileSystemEventArgs e)
        {
            // Do nothing.
        }

        /**
         * A file has changed. We lazily reload the current javascript to be sure we have the latest version.
         * 
         * NOTE: Always happen twice for each file save. (And each file creation)
         */
        private void Files_Changed(object sender, FileSystemEventArgs e)
        {
            ReloadPage();
        }

        /**
         * Adds (or removes) the app to the "run at startup of windows" via the StartupTask class.
         * 
         */
        public async void SetStartupTask(bool doStartup)
        {
            startWhenWindowsStart = doStartup;

#if DEBUG
            // The "HelloCentennialTask" is defined in the wapp project, so are not defined in debug mode.
            return;
#endif


            // "HelloCentennialTask" is the AppId referenced in Package.appxmanifest.
            var startupTask = await Windows.ApplicationModel.StartupTask.GetAsync("HelloCentennialTask");

            if (startWhenWindowsStart)
            {
                var state = await startupTask.RequestEnableAsync();
                switch (state)
                {
                    case Windows.ApplicationModel.StartupTaskState.DisabledByUser:
                        //MessageBox.Show("The task has been disabled by the user");
                        MessageBox.Show(this, "Please enable the app from Windows settings. Go to Apps & Features, then Start-up, then find "+ friendlyAppName + " in the list and enable it.", ScreenSaver.friendlyAppName + " has been disabled from Windows settings");
                        break;
                    case Windows.ApplicationModel.StartupTaskState.Enabled:
                        //MessageBox.Show("The task has been enabled");
                        break;
                }
            }
            else
            {
                startupTask.Disable();
                //MessageBox.Show("The task has been disabled");
            }

            // This is working, but not when installed from a "Windows Application Packaging Project",
            // the application gets sandboxed by Windows, meaning it has no access. 
            // If you compile and run locally this works fine though.
            // 
            /*RegistryKey rk = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);

            try
            {
                if (doStartup)
                {
                    // It should start minimized when windows starts.
                    rk.SetValue(appName, Application.ExecutablePath + " /m");

                    string keyName = regPath + appName;
                    Registry.SetValue(keyName, "startWhenWindowsStart", 1);

                    MessageBox.Show("Registry set with /m, no problems!");
                }
                else
                {
                    rk.DeleteValue(appName, false);

                    string keyName = regPath + appName;
                    Registry.SetValue(keyName, "startWhenWindowsStart", 0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }*/
        }

        /**
         * Set startWhenWindowsStart to true if screen saver is set to start when windows start, otherwise false.
         */
        protected async void FetchStartupValue()
        {
            // "HelloCentennialTask" is the AppId referenced in Package.appxmanifest.
            var startupTask = await Windows.ApplicationModel.StartupTask.GetAsync("HelloCentennialTask");

            if (startupTask.State == Windows.ApplicationModel.StartupTaskState.Enabled)
            {
                startWhenWindowsStart = true;

                // MessageBox.Show("StartupTaskState is enabled");
            }
            else
            {
                startWhenWindowsStart = false;

                // MessageBox.Show("StartupTaskState is disabled");
            }
        }

        public void SetMinutesInRegistry(int minutes)
        {
            startScreenSaverAfterMilliSeconds = minutes * 60 * 1000;

            string keyName = regPath + appName;
            try
            {
                Registry.SetValue(keyName, "minutesBeforeStart", minutes);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void SetMaxProcessorLoadInRegistry(int loadPercentage)
        {
            maxProcessorLoad = (double)loadPercentage / 100;

            string keyName = regPath + appName;
            Registry.SetValue(keyName, "maxProcessorLoad", loadPercentage);
        }
        public void SetShowWelcomeScreenAtStartup(int doShow)
        {
            showWelcomeScreenAtStartup = doShow;

            string keyName = regPath + appName;
            Registry.SetValue(keyName, "showWelcomeScreenAtStartup", showWelcomeScreenAtStartup);
        }
        public void IncreaseHappyStartCount()
        {
            happyStartCount++;

            string keyName = regPath + appName;
            Registry.SetValue(keyName, "happyStartCount", happyStartCount);
        }

        /**
         * Try to exit whatever state and enter settings-state, and if so it pops up a message dialog with the information.
         * If state change fails nothing is shown.
         */
        public void ErrorInJavascript(string errorMessage)
        {
            if (this.InvokeRequired)
            {
                var d = new delegateErrorInJavascript(ErrorInJavascript);
                Invoke(d, new object[] { errorMessage });
            }
            else
            {
                bool res = true;
                if (this.State != States.Settings)
                {
                    res = this.SetSState(States.Settings);
                }

                if (res)
                {
                    JSDebugForm jsdf = new JSDebugForm(friendlyAppName + " found an error in the javascript", errorMessage);
                    jsdf.ShowDialog();

                    //MessageBox.Show(errorMessage, friendlyAppName + " found an error in the javascript");
                }
            }
        }

        #region jsYossGeneral callbacks
        /**
         * Hides the control buttons as long as mouse is not moving.
         */
        public void HideControlBox(bool doHide)
        {
            if (this.InvokeRequired)
            {
                var d = new delegateHideControlBox(HideControlBox);
                Invoke(d, new object[] { doHide });
            }
            else
            {
                controlBoxShouldHide = doHide;
                controlBoxVisible = !doHide; // beatiful
                UpdateControlBoxVisibleState();
            }
        }

        /**
         * Hides the mouse pointer as long as mouse is not moving.
         */
        public void HideMouse(bool doHide)
        {
            if (this.InvokeRequired)
            {
                var d = new delegateHideControlBox(HideMouse);
                Invoke(d, new object[] { doHide });
            }
            else
            {
                mouseShouldHide = doHide;
            }
        }

        /**
         * Minimize the screen saver.
         */
        public void HideScreenSaver(string messageToShow)
        {
            if (this.InvokeRequired)
            {
                var d = new delegateErrorInJavascript(HideScreenSaver);
                Invoke(d, new object[] { messageToShow });
            }
            else
            {
                if (State == States.Running)
                {
                    if(messageToShow != "")
                        MessageToShowOnNextMinimize = messageToShow;

                    SetSState(States.Minimized);
                }
            }
        }

        public void MinimizeOnMouseMove(int minimumMove)
        {
            if (this.InvokeRequired)
            {
                var d = new delegateMinimizeOnMouseMove(MinimizeOnMouseMove);
                Invoke(d, new object[] { minimumMove });
            }
            else
            {
                minimumMouseMoveToMinimize = minimumMove;
            }
        }

        public void MinimizeOnKeyboard(bool pleaseDo)
        {
            if (this.InvokeRequired)
            {
                var d = new delegateHideControlBox(MinimizeOnKeyboard);
                Invoke(d, new object[] { pleaseDo });
            }
            else
            {
                minimizeOnKeyboard = pleaseDo;
            }
        }
        #endregion

        /// <summary>
        /// Minimize screen saver if minimizeOnKeyboard is set and running.
        /// </summary>
        public void KeyDownDoMinimize()
        {
            if (this.InvokeRequired)
            {
                var d = new SafeCallDelegate(KeyDownDoMinimize);
                Invoke(d, new object[] { });
            }
            else
            {
                if (minimizeOnKeyboard && State == States.Running)
                {
                    SetSState(States.Minimized);
                }
            }
        }

        public bool MouseVisible
        {
            get
            {
                return mouseVisible;
            }
            set
            {
                if (State == States.Running)
                {
                    // Since Cursor.Show() and Cursor.Hide() does NOT show or hide the cursor, but increase and
                    // decrease a counter.. 
                    // Two calls to Show() and one call to Hide() does not show the cursor. 
                    // But the second call to Hide() will hide it.
                    //
                    // So we ignore any 'extra' calls with the same value, so the internal counter is always 'one'.
                    // 
                    if (mouseVisible != value)
                    {
                        mouseVisible = value;

                        _cursor();
                    }
                }
            }
        }

        // fuck the name for this shit. (4+ hours for hiding the fucking mouse pointer.)
        private void _cursor()
        {
            if (this.InvokeRequired)
            {
                var d = new SafeCallDelegate(_cursor);
                Invoke(d, new object[] { });
            }
            else
            {
                if (mouseVisible)
                {
                    Cursor.Show();
                }
                else
                {
                    Cursor.Hide();
                }
            }
        }

        protected void UpdateControlBoxVisibleState()
        {
            if (this.InvokeRequired)
            {
                var d = new SafeCallDelegate(UpdateControlBoxVisibleState);
                Invoke(d, new object[] { });
            }
            else
            {
                btnClose.Visible = controlBoxVisible;
                btnMinimize.Visible = controlBoxVisible;
                btnSettings.Visible = controlBoxVisible;
                btnPause.Visible = controlBoxVisible;
            }
        }

        /**
         * Make sure a registry entry exists for the screen saver.
         * 
         */
        protected void CreateRegistryEntry()
        {
            string keyName = regPath + appName;
            string valueName = "Coffe";

            object val = Registry.GetValue(keyName, valueName, null);

            if (val == null)
            {
                // MessageBox.Show("The coffe is missing!");

                // The coffe is missing, which is critical. Restore order. (app has probably just got installed, so set default values)
                Registry.SetValue(keyName, valueName, "always");
                Registry.SetValue(keyName, "minutesBeforeStart", 10);
                // Registry.SetValue(keyName, "startWhenWindowsStart", 1);
                Registry.SetValue(keyName, "maxProcessorLoad", 10);
                Registry.SetValue(keyName, "selectedJavascriptFileName", JavascriptToRun);
                Registry.SetValue(keyName, "happyStartCount", 0);
                Registry.SetValue(keyName, "showWelcomeScreenAtStartup", 1);

                SetStartupTask(true);
            }
            else
            {
                // MessageBox.Show("Coffe for all!");
            }
        }
        protected void FetchSettingsFromRegistry()
        {
            string keyName = regPath + appName;
            startScreenSaverAfterMilliSeconds = 1000 * 60 * (int)Registry.GetValue(keyName, "minutesBeforeStart", 10);
            maxProcessorLoad = (((double)(int)Registry.GetValue(keyName, "maxProcessorLoad", 10)) / 100);
            int slorf = (int)Registry.GetValue(keyName, "startWhenWindowsStart", 1);

            JavascriptToRun = (string)Registry.GetValue(keyName, "selectedJavascriptFileName", "");

            happyStartCount = (int)Registry.GetValue(keyName, "happyStartCount", 0);

            showWelcomeScreenAtStartup = (int)Registry.GetValue(keyName, "showWelcomeScreenAtStartup", 1);

            // startWhenWindowsStart = false;
            // if (slorf == 1)
            //    startWhenWindowsStart = true;
        }

        /**
         * Called every second.
         */
        private void ATimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (State == States.Minimized)
            {
                if(dtGotPaused.AddHours(12) < DateTime.Now)
                {
                    // Screen saver has been paused for more than 12 hours, unpause the poor thing.
                    ScreenSaverIsPaused = false;
                }

                // Never start when computer is locked or user logged out. Or screensaver is paused.
                if (computerIsLocked == false && ScreenSaverIsPaused == false)
                {
                    uint idleTime = IdleTimeFinder.GetIdleTime();
                    Console.WriteLine("idleTime: " + idleTime);

                    /*if (fuckoff == false && yc.hasContacts())
                    {
                        fuckoff = true;
                        List<Contact> c = yc.fetchContacts();
                        Debug.WriteLine(c);
                    }*/

                    if (idleTime >= startScreenSaverAfterMilliSeconds)
                    {
                        double processorTime = cpuCounter.NextValue() / 100;

                        // Since the processorTime can peak momentarily we make an average.
                        processorLoadAverage = processorLoadAverage * 0.9 + processorTime * 0.1;

                        Console.WriteLine("processor time: " + (processorTime * 100) + "%, " + (processorLoadAverage * 100) + " average, wannaStartCount: " + wannaStartCount);

                        if (processorLoadAverage < maxProcessorLoad)
                        {
                            if (wannaStartCount > 2)
                            {
                                // Let's boot the screen saver.
                                ShowScreenSaver();
                            }
                            else
                            {
                                wannaStartCount++;
                            }
                        }
                        else
                        {
                            wannaStartCount = 0;
                        }
                    }
                }
            }
            else if(State == States.Running)
            {
                uint idleTime = IdleTimeFinder.GetIdleTime();
                Console.WriteLine("idleTime: " + idleTime);

                if (controlBoxShouldHide && controlBoxVisible && idleTime >= hideControlBoxAfterMilliSeconds)
                {
                    // Mouse idle, hide them.
                    controlBoxVisible = false;
                    UpdateControlBoxVisibleState();
                }
                else if (!controlBoxVisible && idleTime < hideControlBoxAfterMilliSeconds)
                {
                    // Mouse moving, buttons hidden, show them. 
                    controlBoxVisible = true;
                    UpdateControlBoxVisibleState();
                }

                if (mouseShouldHide && MouseVisible && idleTime >= hideMouseAfterMilliSeconds)
                {
                    // Mouse idle, hide it.
                    MouseVisible = false;
                }
                else if (!MouseVisible && idleTime < hideMouseAfterMilliSeconds)
                {
                    // Mouse moving, pointer hidden, show it.
                    MouseVisible = true;
                }
            }
        }

        private void BTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (State == States.Running)
            {
                if (minimumMouseMoveToMinimize > 0 && lastStateChange.AddSeconds(3) < DateTime.Now)
                {
                    // User want to minimize on mouse move, and it is at least three seconds ago screen saver started.

                    // Whyy is it so hard to find docs about simple functionality like this? 
                    int x = Math.Abs(lastMousePosition.X - Control.MousePosition.X);
                    int y = Math.Abs(lastMousePosition.Y - Control.MousePosition.Y);

                    if(x >= minimumMouseMoveToMinimize || y >= minimumMouseMoveToMinimize)
                    {
                        MinimizeScreenSaver();
                    }
                }

                // Keep updated.
                lastMousePosition = Control.MousePosition;
            }
        }

        // Invoking since we call this from a timer, which is another thread.
        protected void MinimizeScreenSaver()
        {
            if (this.InvokeRequired)
            {
                var d = new SafeCallDelegate(MinimizeScreenSaver);
                Invoke(d, new object[] { });
            }
            else
            {
                SetSState(States.Minimized);
            }
        }

        // Invoking since we call this from a timer, which is another thread.
        protected void ShowScreenSaver()
        {
            if (this.InvokeRequired)
            {
                var d = new SafeCallDelegate(ShowScreenSaver);
                Invoke(d, new object[] { });
            }
            else
            {
                Console.WriteLine("Pickaboo!");

                SetSState(States.Running);
            }
        }

        // Not a problem in release mode, only in debug mode for some reason.
        /*protected void ShutdownCef()
        {
            if (this.InvokeRequired)
            {
                var d = new SafeCallDelegate(ShutdownCef);
                Invoke(d, new object[] { });
            }
            else
            {
                CefSharp.Cef.Shutdown();
            }
        }*/

        protected void SetMessage(string message)
        {
            this.lblMessage.Text = message;
        }

        /**
         * The notify icon in windows bottom-right notification area got double-clicked. Show the settings window.
         */
        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            SetSState(States.Settings);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            SetSState(States.Exiting);
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            SetSState(States.Minimized);
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            SetSState(States.Settings);
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            ScreenSaverIsPaused = true;
            MessageToShowOnNextMinimize = friendlyAppName + " is now paused.";
            SetSState(States.Minimized);
        }

        private void ScreenSaver_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal || WindowState == FormWindowState.Maximized)
            {
                if (State == States.Settings)
                {
                    // NOTE: Never happens. (If the state transitions works as I think..)
                    // Stay minimized!
                    // WindowState = FormWindowState.Minimized;

                    MessageBox.Show("Please close the Settings window first.");
                    MessageBox.Show(settingsForm, "Please close the Settings window first.");
                }
            }
        }

        /**
         * 
         */
        private void ScreenSaver_Activated(object sender, EventArgs e)
        {
            // NOTE: See ScreenSaver_Shown(), event Activated happens too early, from the constructor's call to Show().
        }

        /**
         * Transits from state None to Minimized, only if in state None of course.
         * Reason for doing it here and not in constructor is because it happens later in the 
         * windows forms life cycle.
         * It fixes a bug where the app icon stayed in windows task bar when minimized 
         * from the beginning when the app started.
         * 
         * Life cycle:
         * https://docs.microsoft.com/en-us/dotnet/framework/winforms/order-of-events-in-windows-forms
         */
        private void ScreenSaver_Shown(object sender, EventArgs e)
        {
            if (this.State == States.None)
            {
                // MessageBox.Show("Shown: Just started, so minimizing.");
                TestStuffAtStartupButNotInConstructor();

                if (showWelcomeScreenAtStartup > 0)
                {
                    // MessageBox.Show(friendlyAppName + " are always minimized into the system tray, the bottom-right area in the windows task-bar. Double-click it's icon to bring up the settings. " + happyStartCount, friendlyAppName);

                    welcomeForm = new WelcomeForm(this);
                    welcomeForm.Show();
                    welcomeForm.Activate(); // obs! Focus on the window, make sure it's shown in task bar.
                }

                SetSState(States.Minimized);
            }
        }

// TODO: Försöker åstadkomma att den återaktiverar skärmsläckaren när den förlorar fokus. 
//  Jag tror ScreenSaver_Deactivate() kan fungera, prova lite till. 

        private void ScreenSaver_Enter(object sender, EventArgs e)
        {
            // Never happens.
            Debug.WriteLine("Entering blargh!");
        }
        private void daPanel_Enter(object sender, EventArgs e)
        {
            // Happens, once, ever.
            Debug.WriteLine("Entering slork!");
        }
        private void daPanel_Leave(object sender, EventArgs e)
        {
            // Never happens.
            Debug.WriteLine("Exiting slork!");
        }
        private void ScreenSaver_Deactivate(object sender, EventArgs e)
        {
            Debug.WriteLine("Slorked deactivation!");

            if(State == States.Running)
            {
                Debug.WriteLine("Running hard.");

                this.Activate();
            }
        }

        private void ScreenSaver_FormClosed(object sender, FormClosedEventArgs e)
        {
            // By setting CefSharpSettings.ShutdownOnExit to false in the constructor, we can manually dispose browser object.
            browser.Dispose();
        }

        private void ScreenSaver_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Not triggering with Alt+F4 !!
            // MessageBox.Show(e.CloseReason.ToString());
        }

        /**
         * These menuitems in the activity fields right click menu.
         * 
         */
        private void MenuItemPauseScreensaver_Click(object sender, EventArgs e)
        {
            ScreenSaverIsPaused = !ScreenSaverIsPaused;
        }
        private void MenuItemSettings_Click(object sender, EventArgs e)
        {
            SetSState(States.Settings);
        }
        private void BootScreensaverToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetSState(States.Running);
        }
        private void QuitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetSState(States.Exiting);
        }

        /**
         * Well, to get the menu to show up also when left-clicking, this seem to be the hack needed.
         * https://stackoverflow.com/questions/2208690/invoke-notifyicons-context-menu
         */
        private void NotifyIcon1_Click(object sender, EventArgs e)
        {
            MethodInfo mi = typeof(NotifyIcon).GetMethod("ShowContextMenu", BindingFlags.Instance | BindingFlags.NonPublic);
            mi.Invoke(notifyIcon1, null);

            //notifyIcon1.ContextMenuStrip.Show(Control.MousePosition);
        }

        // Does not exist in Forms..
        // https://social.msdn.microsoft.com/Forums/windowsapps/en-US/96f3dc34-cb5c-485c-a70e-b43e78a61aa0/how-can-i-detect-how-my-app-was-started-via-start-menu-or-when-windows-start?forum=wpdevelop
        //protected override void OnActivated(IActivatedEventArgs args)
        //{
        //}
    }

    /// <summary>
    /// Disable the right click menu.
    /// 
    /// Here's how to modify it's content:
    /// https://ourcodeworld.com/articles/read/449/how-to-add-new-items-to-the-native-context-menu-on-a-cefsharp-control-in-winforms
    /// </summary>
    public class yossContextMenuHandler : IContextMenuHandler
    {
        public void OnBeforeContextMenu(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame, IContextMenuParams parameters, IMenuModel model)
        {
            // do nothing.
        }

        public bool OnContextMenuCommand(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame, IContextMenuParams parameters, CefMenuCommand commandId, CefEventFlags eventFlags)
        {
            return false;
        }

        public void OnContextMenuDismissed(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame)
        {
            // do nothing.
        }

        public bool RunContextMenu(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame, IContextMenuParams parameters, IMenuModel model, IRunContextMenuCallback callback)
        {
            // For some reason, it should return true to disable the menu. "For custom display return true.." seem to tell it to bugger off an leave it to me.
            return true;
        }
    }

    /**
     * Extracts "index.html" and try to load the file from the local folder when the uri looks like "app://local/index.html".
     * 
     * See Main() in Program.cs where we register this class.
     * 
     */
    public class yossSchemeHandler : ISchemeHandlerFactory
    {
        private static string pathToDocs = "";
        private string reservedFilename = "user_selected_javascript.js";

        public static string PathToDocs
        {
            get
            {
                return pathToDocs;
            }
        }

        public yossSchemeHandler()
        {
            FetchDocumentsPathAsync();
        }

        /**
         * Converts the uri to a local path, loads the file content and return it.
         * 
         * Tries to find the file first in the Documents/YourOwnScreenSaver directory, 
         * then in the app installation directory.
         * Meaning user can replace index.html and javascript.js with his own files.
         * 
         * If the requested filename equals reservedFilename it will be replaced with whatever file the
         * user has selected. (This is reserved for the javascript file.)
         * 
         * Returns the string or byte array depending on the file's extension. 
         * The parameter extension are set to the file's extension.
         */
        private IResourceHandler GetFileContent(Uri uri, out string extension)
        {
            var path = uri.LocalPath.Substring(1);
            path = string.IsNullOrWhiteSpace(path) ? "" : path;
            
            if(path == reservedFilename)
            {
                // Replace with user selected file.
                try
                {
                    extension = Path.GetExtension(ScreenSaver.javascriptToRun);

                    string fileContent = File.ReadAllText(ScreenSaver.javascriptToRun);

                    // if() probably unneccesary since ReadAllText() throws an exception if file are not found.
                    if(fileContent != null)
                    {
                        // Deprecated:
                        // return ResourceHandler.FromString(fileContent, extension);

                        // Nice to know it is possible to specify which params to give.
                        return ResourceHandler.FromString(fileContent, mimeType: Cef.GetMimeType(extension));
                    }
                }
                catch(Exception)
                {
                    // Mhm, will popup behind settings screen.
                    //MessageBox.Show("The javascript file you have selected no longer exists! Screen saver will use the default file.");

                    // This file always exists, at least in the app installation directory.
                    path = "javascript.js";
                }
            }

            // First try to find the file in the Documents dir, THEN the app installation directory. (look for users file first)
            string appPath = Path.GetDirectoryName(Application.ExecutablePath);
            string ap = Path.Combine(appPath, path);
            string dp = Path.Combine(pathToDocs, path);

            string[] paths = {dp, ap};

            foreach (string p in paths)
            {
                try
                {
                    extension = Path.GetExtension(p);

                    // Try fetch the file content and return a resourcehandler to cefsharp. 
                    switch(extension)
                    {
                        case ".js":
                        case ".html":
                            {
                                string fileContent = File.ReadAllText(p);
                                if (fileContent != null)
                                    return ResourceHandler.FromString(fileContent, mimeType: Cef.GetMimeType(extension));
                                break;
                            }
                        default:
                            {
                                byte[] fileContent = File.ReadAllBytes(p);
                                if (fileContent != null)
                                    return ResourceHandler.FromByteArray(fileContent, mimeType: Cef.GetMimeType(extension));
                                break;
                            }
                    }

                }
                catch(Exception)
                {
                    // Do nothing.
                }
            }

            // No file found, return null. (This will produce a crash in Create() further down.)
            extension = "";
            return null;
        }

        // Produce a path to ../Documents/YourOwnScreenSaver/
        private async void FetchDocumentsPathAsync()
        {
            StorageFolder ourFolder = await ScreenSaver.FetchDocumentsPathAsync();

            //StorageFolder docsFolder = KnownFolders.DocumentsLibrary;
            //StorageFolder ourFolder = await docsFolder.CreateFolderAsync(ScreenSaver.appName, CreationCollisionOption.OpenIfExists);

            // NOTE: Since this happens async, it might introduce a hard to find bug where the pathToDocs are not yet set
            // in function get_content() .. 
            pathToDocs = ourFolder.Path;
        }

        /**
         * Cefsharp call this function for loading of any file, html, js, css. 
         * 
         * Calls GetFileContent() internally.
         * 
         */
        public IResourceHandler Create(IBrowser browser, IFrame frame, string schemeName, IRequest request)
        {
            var uri = new Uri(request.Url);
            IResourceHandler fileContent = GetFileContent(uri, out var extension);

            if (fileContent != null)
            {
                return fileContent;
            }
            else
            {
                // File not found. Tell user there is a file missing.
                string fileName = uri.ToString();
                fileName = fileName.Replace("app://local/", "");

                ScreenSaver ss = ScreenSaver.GetInstance();
                ss.ErrorInJavascript("File not found: " + fileName + Environment.NewLine);

                // Returning null makes the javascript fail and the console says "Failed to load resource: net::ERR_FAILED".
                return null;
            }
        }
    }

    public class yossKeyboardHandler : IKeyboardHandler
    {
        protected ScreenSaver screenSaver;
        public yossKeyboardHandler(ScreenSaver screenSaver)
        {
            this.screenSaver = screenSaver;
        }

        public bool OnKeyEvent(IWebBrowser chromiumWebBrowser, IBrowser browser, KeyType type, int windowsKeyCode, int nativeKeyCode, CefEventFlags modifiers, bool isSystemKey)
        {
            return false;
        }

        public bool OnPreKeyEvent(IWebBrowser chromiumWebBrowser, IBrowser browser, KeyType type, int windowsKeyCode, int nativeKeyCode, CefEventFlags modifiers, bool isSystemKey, ref bool isKeyboardShortcut)
        {
            screenSaver.KeyDownDoMinimize();

            return false;
        }
    }

    // ProcessRequest() returns true, and that makes the magic.
    /*public class MyResourceHandler : IResourceHandler
    {
        public void Cancel()
        {
            throw new NotImplementedException();
        }

        public bool CanGetCookie(Cookie cookie)
        {
            throw new NotImplementedException();
        }

        public bool CanSetCookie(Cookie cookie)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public void GetResponseHeaders(IResponse response, out long responseLength, out string redirectUrl)
        {
            throw new NotImplementedException();
        }

        public bool ProcessRequest(IRequest request, ICallback callback)
        {
            return true;
        }

        public bool ReadResponse(Stream dataOut, out int bytesRead, ICallback callback)
        {
            throw new NotImplementedException();
        }
    }*/
}
