using AD_CW01_Winform.Presentation.Forms.Authentication;
using System;
using System.Drawing;
using System.Windows.Forms;
using Material3.Core;
using Material3.WinForms.Theming;

namespace AD_CW01_Winform
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            System.Windows.Forms.Application.EnableVisualStyles();

            System.Windows.Forms.Application
                .SetCompatibleTextRenderingDefault(false);

            // Material 3 Theme
            ThemeManager.Apply(
                MaterialTheme.FromSeed(
                    ColorTranslator.FromHtml("#FD6F03").ToCore()
                ),
                isDark: false
            );


            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            //ApplicationConfiguration.Initialize();
            System.Windows.Forms.Application.Run(new frmLogin());
        }
    }
}