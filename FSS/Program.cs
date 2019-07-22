using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Threading;
using System.Diagnostics;
using CefSharp.WinForms;
using CefSharp;
using Windows.ApplicationModel;
using Windows.Storage;
using Microsoft.Win32;

namespace FSS
{
    static class Program
    {
        // Cannot be readonly since it is assigned in FetchDocumentsPathAsync().
        public static string pathToDocs = null;

        private static ScreenSaver screenSaver = null;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // Make sure we are the only running instance of the screen saver.
            /*string location = System.Reflection.Assembly.GetEntryAssembly().Location;
            string filename = System.IO.Path.GetFileNameWithoutExtension(location);
            Process[] processes = Process.GetProcessesByName(filename);

            if(processes.Count() > 1)
            {

            }*/

            // Make sure we are the only running instance of the screen saver.
            Mutex mutex = new Mutex(false, "yossSingleInstanceMutex");
            try
            {
                if (mutex.WaitOne(0, false))
                {
                    // Run the application. 
                    // NOTE: The finally clause below is not run until the app exits, which is why
                    // the mutex becomes busy as soon as one instance is running.
                    // Since we never call mutex.ReleaseMutex() it will always be busy.

                    string arg = "";

                    if (args.Length > 0)
                    {
                        // We expect one param only, two characters long: "/s"
                        arg = args[0].ToLower().Trim().Substring(0, 2);
                    }

                    RunApplication(arg);
                }
                else
                {
                    MessageBox.Show("An instance is already running. You find it in the Windows notification area, normally next to the Windows clock.", ScreenSaver.friendlyAppName);
                }
            }
            finally
            {
                if (mutex != null)
                {
                    mutex.Close();
                    mutex = null;
                }
            }
        }

        private static void RunApplication(string arg)
        {
            FetchDocumentsPathAsync();

            SystemEvents.SessionSwitch += SystemEvents_SessionSwitch;

            // Init cefsharp when app starts to avoid certain problems.
            {
                CefSharp.Cef.EnableHighDPISupport();

                MySchemeHandler mySchemeHandler = new MySchemeHandler();

                var settings = new CefSettings();
                settings.RegisterScheme(new CefCustomScheme
                {
                    SchemeName = "app",     // Make sure any call to "app://local/blargh.html" trigger MySchemeHandler!
                    SchemeHandlerFactory = mySchemeHandler,
                    IsSecure = true     //treated with the same security rules as those applied to "https" URLs
                });

                // Disabling cache since we want the button "Reload script" to actually reload it from disc.
                settings.CachePath = null;
                settings.CefCommandLineArgs.Add("disable-application-cache", "1");

                CefSharp.Cef.Initialize(settings);
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Exceptions happening in other threads must be catched this way.
            //  http://seesharpconcepts.blogspot.com/2013/11/catching-exceptions-from-different.html
            // 
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            try
            {
                screenSaver = new ScreenSaver(arg);
                Application.Run(screenSaver);
            }
            catch (Exception ex)
            {
                // Exceptions in this thread is catched here.
                StoreExceptionMessage(ex);
            }
            finally
            {
                // App finished running, do cleanup.
                SystemEvents.SessionSwitch -= SystemEvents_SessionSwitch;
            }
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = (Exception)e.ExceptionObject;

            StoreExceptionMessage(ex);
        }

        // We are looking for a file not found exception in release mode, so store all we can about it. 
        private static void StoreExceptionMessage(Exception ex)
        {
            string path = pathToDocs + @"\errors.txt";

            System.IO.StreamWriter objWriter = new System.IO.StreamWriter(path, false);

            objWriter.Write("Message: " + ex.Message);
            objWriter.Write("Source: " + ex.Source);
            objWriter.Write("StackTrace: " + ex.StackTrace);
            objWriter.Close();
        }

        // In release mode, sets the path to Documents\YourOwnScreenSaver. 
        // In debug mode it simply sets it to C:\\yoss.
        private static async void FetchDocumentsPathAsync()
        {
            StorageFolder docsFolder = KnownFolders.DocumentsLibrary;
            StorageFolder ourFolder = await docsFolder.CreateFolderAsync(ScreenSaver.appName, CreationCollisionOption.OpenIfExists);

            pathToDocs = ourFolder.Path;
        }

        /**
         * Lock, login, unlock, logout. We want to keep track of these events so the screen saver does not start while user have
         * the lock screen or has not even logged in yet.
         * 
         * Still not working when user _start_ the computer, as we must assume user is starting the app from the start menu, 
         * i.e we must assume we are logged in when starting. Which is not the case when the computer starts.
         */
        private static void SystemEvents_SessionSwitch(object sender, SessionSwitchEventArgs e)
        {
            if (screenSaver == null)
                return;

            if (e.Reason == SessionSwitchReason.SessionUnlock ||
                e.Reason == SessionSwitchReason.SessionLogon)
            {
                // Console.WriteLine("Unlocking computer!" + e.Reason.ToString());
                screenSaver.ComputerIsLocked = false;
            }
            else if (e.Reason == SessionSwitchReason.SessionLock ||
                e.Reason == SessionSwitchReason.SessionLogoff)
            {
                // Console.WriteLine("Locking computer!" + e.Reason.ToString());
                screenSaver.ComputerIsLocked = true;
            }
        }
    }
}
