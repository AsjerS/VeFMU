namespace VeFMU;

internal sealed class ProfilesManager
{
    private Dictionary<string, ProfileConfig> _profiles =
        [with(StringComparer.OrdinalIgnoreCase)];

    public IReadOnlyDictionary<string, ProfileConfig> Profiles =>
        _profiles;

    public bool TryReload()
    {
        if (!Directory.Exists(AppPaths.ProfilesDirectory))
            return false;

        var loaded = new Dictionary<string, ProfileConfig>(StringComparer.OrdinalIgnoreCase);

        foreach (var file in Directory.EnumerateFiles(AppPaths.ProfilesDirectory, "*.toml"))
        {
            string name = Path.GetFileNameWithoutExtension(file);
            var profile = ProfileConfig.LoadFile(file);

            if (profile is null)
                return false;

            loaded[name] = profile;
        }

        _profiles = loaded;
        return true;
    }

    public ProfileConfig? Get(string profileName) =>
        _profiles.TryGetValue(profileName, out var profile) ? profile : null;

    public bool Exists(string profileName) =>
        _profiles.ContainsKey(profileName);
}
