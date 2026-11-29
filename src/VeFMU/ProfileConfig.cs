using Tomlyn;
using VeCore;

namespace VeFMU;

internal sealed class ProfileConfig
{
    public AppHotkey? Hotkey { get; set; }

    public Dictionary<string, FanRule> Fans { get; set; } = [];

    public static ProfileConfig? LoadFile(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
                return null;

            string tomlText = File.ReadAllText(filePath);
            var profile = TomlSerializer.Deserialize<ProfileConfig>(tomlText);

            if (profile is null)
                return null;

            foreach (var (fanId, rule) in profile.Fans)
            {
                if (rule.SpeedCurve.Any(p => p.Count != 2))
                    throw new FormatException(
                        $"Invalid SpeedCurve point for fan '{fanId}'.\n" +
                        $"Each point must be like [Temperature, Speed].");

                rule.SpeedCurve.Sort((a, b) => a[0].CompareTo(b[0]));
            }

            return profile;
        }
        catch (Exception ex)
        {
            AppDialogs<AppInfo>.Error(
                $"Failed to read profile '{Path.GetFileName(filePath)}':\n\n{ex.Message}");
            return null;
        }
    }
}
