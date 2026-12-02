using VeCore;

namespace VeFMU;

internal sealed class AppInfo : IAppInfo
{
    public static string Name => "VeFMU";
    public static bool RequiresElevation => true;
}
