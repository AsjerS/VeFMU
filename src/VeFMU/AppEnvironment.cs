using VeCore;

namespace VeFMU;

internal sealed class AppEnvironment
{
    public static bool EnsurePrerequisites(HardwareService hardwareService)
    {
        try
        {
            Directory.CreateDirectory(AppPaths.ProfilesDirectory);

            if (!Directory.EnumerateFiles(AppPaths.ProfilesDirectory, "*.toml").Any())
                File.WriteAllText(
                    Path.Combine(AppPaths.ProfilesDirectory, "default.toml"),
                    hardwareService.GenerateDefaultToml()
                );
        }
        catch (Exception ex)
        {
            AppDialogs<AppInfo>.Error($"Failed to set up profiles directory:\n\n{ex.Message}");
            return false;
        }

        return true;
    }
}
