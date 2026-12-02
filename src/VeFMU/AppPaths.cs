namespace VeFMU;

internal static partial class AppPaths
{
    public static string AppDirectory { get; } =
        AppDomain.CurrentDomain.BaseDirectory;

    public static bool IsPortable { get; } =
        File.Exists(Path.Combine(
            AppDirectory,
            "config.toml"
        ));

    public static string ConfigDirectory { get; } = IsPortable
        ? AppDirectory
        : Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            AppInfo.Name
        );

    public static string ConfigFile { get; } =
        Path.Combine(
            ConfigDirectory,
            "config.toml"
        );

    public static string ProfilesDirectory { get; } =
        Path.Combine(
            ConfigDirectory,
            "profiles"
        );
}
