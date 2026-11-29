using System.Diagnostics.CodeAnalysis;
using Tomlyn;
using Tomlyn.Model;
using VeCore;

namespace VeFMU;

internal sealed partial class AppConfig : AppConfigHandler<AppConfig, AppInfo>
{
    public int ConfigVersion_DoNotModify { get; set; } = Migrator.TargetVersion;
    public int PollIntervalMs { get; set; } = 3000;
    public string StartupProfile { get; set; } = "default";

    public static AppConfig? Load()
    {
        if (File.Exists(AppPaths.ConfigFile))
        {
            if (Migrator.TryMigrate(File.ReadAllText(AppPaths.ConfigFile),
                out var migratedText))
            {
                File.WriteAllText(AppPaths.ConfigFile, migratedText);
            }
        }

        var config = Load(AppPaths.ConfigFile);
        if (config is not null) return config;

        return new AppConfig().Save();
    }

    private static class Migrator
    {
        private const string VersionKey = nameof(ConfigVersion_DoNotModify);

        private static readonly Action<TomlTable>[] Migrations =
        [
        ];

        public static readonly int TargetVersion = Migrations.Length + 1;

        public static bool TryMigrate(
            string tomlText,
            [NotNullWhen(true)] out string? migratedText)
        {
            migratedText = null;

            if (tomlText.Contains($"{VersionKey} = {TargetVersion}", StringComparison.Ordinal))
                return false;

            TomlTable? model = TomlSerializer.Deserialize<TomlTable>(tomlText);
            if (model == null) return false;

            int currentVersion = model.TryGetValue(VersionKey, out var verObj) && verObj is long l
                ? (int)l
                : 1;
            if (currentVersion >= TargetVersion) return false;

            for (int i = currentVersion - 1; i < Migrations.Length; i++)
            {
                Migrations[i](model);
            }

            model[VersionKey] = TargetVersion;
            migratedText = FormatToml(TomlSerializer.Serialize(model));
            return true;
        }
    }

    public AppConfig Save() => Save(AppPaths.ConfigFile);
}
