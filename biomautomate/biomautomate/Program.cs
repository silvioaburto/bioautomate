
using System.Windows.Forms;
using Amyris.Device.Controllers.Agilent;

namespace biomautomate
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            //ApplicationConfiguration.Initialize();
            MessageBox.Show("Test");
            VStack vs = new VStack();
            vs.ShowDiagnostics();
            Application.Run(new Form1());
        }
    }
}