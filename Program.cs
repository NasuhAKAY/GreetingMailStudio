using GreetingMailStudio.Forms;
using GreetingMailStudio.Services;

namespace GreetingMailStudio;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Load saved language preference before showing the form
        var storage = new LocalStorageService();
        var settings = storage.LoadSettings();
        var localization = new LocalizationService(settings.Language);

        Application.Run(new MainForm());
    }
}
