using System;
using System.Windows.Forms;
using LibraryCatalog.Data;
using LibraryCatalog.Forms;
using LibraryCatalog.Modules;

namespace LibraryCatalog
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var storage = new LocalStorage();
            var audio = new AudioModule();
            var animation = new AnimationModule();
            var controller = new LibraryController(storage, audio);

            Application.Run(new AuthForm(controller, audio, animation));
        }
    }
}