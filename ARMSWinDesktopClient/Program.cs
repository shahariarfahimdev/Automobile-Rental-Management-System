using System;
using System.Windows.Forms;

namespace ARMSWinDesktopClient;
internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new mainWelcomeForm());
    }
}
