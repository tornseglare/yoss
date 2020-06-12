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
using System.Collections;

namespace FSS
{
    static class Program
    {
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

                    /*string arg = "";

                    if (args.Length > 0)
                    {
                        // We expect one param only, two characters long: "/s"
                        arg = args[0].ToLower().Trim().Substring(0, 2);
                    }*/

                    // CHANGE 2020-02-11: The crash form is no longer shown, instead it crashes. 
                    // Reason: I just got one email with an incomplete copy of the exception. It is better to collect the statistics from windows store.
                    _ = RunApplication();
                    
                    /*
                    string exceptionMsg = RunApplication();

                    if(exceptionMsg != null)
                    {
                        ShowCrashForm(exceptionMsg);
                    }
                    */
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

        private static string RunApplication()
        {
            string exceptionMsg = null;

            // Exceptions happening in other threads must be catched this way.
            //  http://seesharpconcepts.blogspot.com/2013/11/catching-exceptions-from-different.html
            // 
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            try
            {
                ExceptionHandler.FetchDocumentsPathAsync();

                // This is just an attempt to make sure ExceptionHandler.pathToDocs has time to get initialized. 
                // (It happened once during debug, that the pathToDocs was null.)
                Thread.Sleep(100);

                SystemEvents.SessionSwitch += SystemEvents_SessionSwitch;

                // Init cefsharp when app starts to avoid certain problems.
                {
                    CefSharp.Cef.EnableHighDPISupport();

                    yossSchemeHandler mySchemeHandler = new yossSchemeHandler();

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

                    // It might be useful to be able to fins the cache-folder, fex. Documents\YourOwnScreenSaver\cache\Local Storage\.
                    settings.CachePath = ExceptionHandler.pathToDocs + @"\cache";

                    // Here you can set javascript flags.
                    // http://cefsharp.github.io/api/55.0.0/html/P_CefSharp_CefSettings_JavascriptFlags.htm
                    // https://peter.sh/experiments/chromium-command-line-switches/#allow-running-insecure-content
                    // https://electronjs.org/docs/api/chrome-command-line-switches
                    settings.JavascriptFlags = "";

                    // We are experimentally telling cefsharp to run when there is time for it.
                    // settings.MultiThreadedMessageLoop = false;

                    // Some talk about security, how to disable remote debugging. (to tap on the browsers console etc.)
                    // https://magpcss.org/ceforum/viewtopic.php?f=10&t=15801

                    // Example: Disable GPU Acceleration
                    // Läsvärt: https://github.com/cefsharp/CefSharp/wiki/General-Usage#cefsettings-and-browsersettings
                    // settings.CefCommandLineArgs.Add("disable-gpu", "1");

                    CefSharp.Cef.Initialize(settings);
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
            }
            catch(Exception ex)
            {
                // Exceptions in this thread is catched here.
                exceptionMsg = ExceptionHandler.StoreExceptionMessage(ex);

                // App crash, do cleanup.
                SystemEvents.SessionSwitch -= SystemEvents_SessionSwitch;

                throw ex;

                // return exceptionMsg;
            }

            try
            {
                // We are experimentally telling cefsharp to run when there is time for it.
                // The side effect is that the cef message loop with the main application, which means
                // key events first go through the winform. So we can intercept them.
                // 
                // https://stackoverflow.com/questions/36635808/cefsharp-and-previewkeydown-event-not-working
                // https://github.com/cefsharp/CefSharp/blob/cefsharp/49/CefSharp.WinForms.Example/Program.cs#L63
                // 
                // Application.Idle += (s, e) => Cef.DoMessageLoopWork();

                screenSaver = ScreenSaver.GetInstance();
                Application.Run(screenSaver);
            }
            catch (Exception ex)
            {
                // Exceptions in this thread is catched here.
                exceptionMsg = ExceptionHandler.StoreExceptionMessage(ex);

                // When an exception happens normal cleanup does not happen. Shutdown cef here.
                CefSharp.Cef.Shutdown();

                throw ex;
            }
            finally
            {
                // App finished running, do cleanup.
                // Application.Idle -= (s, e) => Cef.DoMessageLoopWork();
                SystemEvents.SessionSwitch -= SystemEvents_SessionSwitch;
                AppDomain.CurrentDomain.UnhandledException -= CurrentDomain_UnhandledException;
            }

            return exceptionMsg;
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = (Exception)e.ExceptionObject;

            string exceptionMsg = ExceptionHandler.StoreExceptionMessage(ex);

            // CHANGE 2020-02-11: Throwing instead of showing exceptions.
            throw ex;

            // if(exceptionMsg != null)
            //    ShowCrashForm(exceptionMsg);
        }

        private static void ShowCrashForm(string exceptionMsg)
        {
            exceptionMsg = "Ouch, the app crashed! You would help us tremendously if you would copy this error message and send it to support@madskullcreations.com:" +
                Environment.NewLine + "[" + Environment.NewLine + exceptionMsg +
                Environment.NewLine + "]" + Environment.NewLine +
                "Thanks a lot!";

            CrashForm cf = new CrashForm("An exception happened in " + ScreenSaver.friendlyAppName, exceptionMsg);
            cf.ShowDialog();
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

    static class ExceptionHandler
    {
        // Cannot be readonly since it is assigned in FetchDocumentsPathAsync().
        public static string pathToDocs = null;

        /**
         * NOTE: Is not async, as making the app wait for this during startup make it never return. 
         * 
         * In release mode, sets the path to Documents\YourOwnScreenSaver. 
         * In debug mode it simply sets it to C:\\yoss.
         */
        public static async void FetchDocumentsPathAsync()
        {
            StorageFolder ourFolder = await ScreenSaver.FetchDocumentsPathAsync();
            //StorageFolder docsFolder = KnownFolders.DocumentsLibrary;
            //StorageFolder ourFolder = await docsFolder.CreateFolderAsync(ScreenSaver.appName, CreationCollisionOption.OpenIfExists);

            pathToDocs = ourFolder.Path;
        }

        // Store all we can about the exception to the file errors.txt. Also return file content as text.
        // We are looking for a file not found exception in release mode, so store all we can about it. 
        public static string StoreExceptionMessage(Exception ex)
        {
            string path = pathToDocs + @"\errors.txt";

            System.IO.StreamWriter objWriter = new System.IO.StreamWriter(path, true);

            string txt = ExceptionAsText(ex);
            objWriter.Write(txt);
            objWriter.Close();

            return txt;
        }

        private static string ExceptionAsText(Exception ex)
        {
            string txt = "Message: " + ex.Message + Environment.NewLine;
            txt += "Source: " + ex.Source + Environment.NewLine;
            txt += "StackTrace: " + ex.StackTrace + Environment.NewLine;
            txt += "Data:" + Environment.NewLine;

            if (ex.Data.Count > 0)
            {
                foreach (DictionaryEntry pair in ex.Data)
                {
                    txt += pair.Key.ToString() + ": " + pair.Value + Environment.NewLine;
                }
            }
            else
            {
                txt += "no data" + Environment.NewLine;
            }

            return txt;
        }
    }
}
