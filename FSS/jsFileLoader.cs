using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.Windows.Forms;
using System.Threading;

namespace FSS
{
    /**
     * Works, but are not used. 
     * TODO: A few helper functions for people writing a neat screen saver:
     * 1. isMinimized() ..cefsharp do pause the javascript when minimized, at least toggle it down. 
     *    but it might be nice for the js to _know_ it is minimized.
     * 2. getContactList() to create an insulter screen saver which insult all your friends.
     * 3. ... anything actually. :)
     */
    public class jsYossGeneral
    {
        protected string lastError = "";

        // Static since it is set from ScreenSaver class whenever user changes which javascript file to run.
        public static string userJavascriptFilePath = "";

        public string getLastError()
        {
            return lastError;
        }

        // This popups a Windows messagebox, and returns "Fralla" for the javascript to eat. It is a great way to test the communication is working. 
        // Also note the small letter in 'get', this is js-standard so stick with it to decrease problems.
        public string getFralla(string paramOne, Int32 paramTwo)
        {
            MessageBox.Show("Skrolf: " + paramOne + " med hallon " + paramTwo);

            return "Fralla";
        }

        /* Returns a semi-colon separated list of all files in the users Documents\YourOwnScreenSaver directory.
         * 
         * searchPattern can be used to filter specific file format(s).
         * Example:
         *  files = jsFileLoader.getHomeDirectoryFiles("*.html|*.js");
         *  files might look like this: "index.html;last.html;all.js;mostly.js"
         *  First the html files, then the js files, the order you specify in the searchPattern.
         */
        public string getHomeDirectoryFiles(string searchPattern = "*.*")
        {
            string[] patterns = searchPattern.Split('|');

            string dir = Program.pathToDocs;
            string files = "";

            foreach (string pattern in patterns)
            {
                string[] fileNames = Directory.GetFiles(dir, pattern);

                foreach (string fileName in fileNames)
                {
                    files += Path.GetFileName(fileName) + ";";
                }
            }

            if(files.Length > 0)
            {
                // Just remove last semicolon.
                files = files.Substring(0, files.Length - 1);
            }


            Console.WriteLine(files);

            return files;
        }

        /* Returns the files content as a string, or null if it could not be loaded.
         * 
         */
        /*public string loadUserJavascript()
        {
            try
            {
                StreamReader sr = new StreamReader(userJavascriptFilePath);

                string text = sr.ReadToEnd();

                sr.Close();

                return text;
            }
            catch (Exception ex)
            {
                lastError = ex.Message;
                return null;
            }
        }*/
    }
}