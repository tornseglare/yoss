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

namespace FSS
{
    static class Program
    {
        private static string pathToDocs = null;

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

            try
            {
                Application.Run(new ScreenSaver(arg));
            }
            catch (Exception ex)
            {
                string path = pathToDocs + @"\errors.txt";

                // We are looking for a file not found exception in release mode, so store all we can about it. 
                System.IO.StreamWriter objWriter = new System.IO.StreamWriter(path, false);

                objWriter.Write("Message: " + ex.Message);
                objWriter.Write("Source: " + ex.Source);
                objWriter.Write("StackTrace: " + ex.StackTrace);
                objWriter.Close();
            }
        }

        // In release mode, sets the path to Documents\YourOwnScreenSaver. 
        // In debug mode it simply sets it to C:\\yoss.
        private static async void FetchDocumentsPathAsync()
        {
#if !DEBUG
            StorageFolder docsFolder = KnownFolders.DocumentsLibrary;
            StorageFolder ourFolder = await docsFolder.CreateFolderAsync(ScreenSaver.appName, CreationCollisionOption.OpenIfExists);

            pathToDocs = ourFolder.Path;
#else
            pathToDocs = @"C:\\yoss";
#endif
        }
    }
}
