using VeCore;

namespace VeFMU;

internal static class Program
{
    [STAThread]
    static async Task Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);

        Application.ThreadException += (_, e) =>
            AppDialogs<AppInfo>.Error(e.Exception);

        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            AppDialogs<AppInfo>.Error((Exception)e.ExceptionObject);

        try
        {
            var config = AppConfig.Load();
            if (config is null) return;

            using var hardwareService = new HardwareService();

            if (!AppEnvironment.EnsurePrerequisites(hardwareService))
                return;

            Application.Run(new FanContext(config, hardwareService));
        }
        catch (Exception ex)
        {
            AppDialogs<AppInfo>.Error(ex);
        }
    }
}
