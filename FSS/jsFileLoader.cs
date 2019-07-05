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
    public class jsFileLoader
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