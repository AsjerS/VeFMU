using Tomlyn.Model;
using VeCore;

namespace VeFMU;

internal sealed partial class AppConfig
    : AppConfigHandler<AppConfig, AppInfo>, IConfigMigrations
{
    public static Action<TomlTable>[] Migrations { get; } = [];

    public int PollIntervalMs { get; set; } = 3000;
    public string StartupProfile { get; set; } = "default";

    public static AppConfig? Load()
        => Load(AppPaths.ConfigFile) ?? new AppConfig().Save();

    public AppConfig Save() => Save(AppPaths.ConfigFile);
}
