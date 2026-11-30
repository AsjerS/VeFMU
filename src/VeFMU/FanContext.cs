using System.Diagnostics;
using System.Globalization;
using VeCore;

namespace VeFMU;

internal sealed class FanContext : ApplicationContext
{
    private readonly AppConfig _config;
    private readonly ProfilesManager _profilesManager;
    private readonly HardwareService _hardwareService;
    private readonly NotifyIcon _trayIcon;
    private readonly ToolStripMenuItem _profilesSubMenu;
    private readonly System.Windows.Forms.Timer _pollTimer;
    private readonly List<HotkeyListener> _hotkeyListener = [];

    private string _activeProfileName;


    public FanContext(AppConfig config, HardwareService hardwareService)
    {
        _config = config;
        _hardwareService = hardwareService;
        _profilesManager = new ProfilesManager();

        if (!_profilesManager.TryReload()
            || _profilesManager.Profiles.Count == 0)
            throw new InvalidOperationException(
                "No valid profiles found, startup aborted.");

        _activeProfileName = _profilesManager.Exists(_config.StartupProfile)
            ? _config.StartupProfile
            : _profilesManager.Profiles.Keys.First();

        _profilesSubMenu = new ToolStripMenuItem("Profiles");

        _trayIcon = new NotifyIcon
        {
            Text = AppInfo.Name,
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath),
            ContextMenuStrip = new ContextMenuStrip
            {
                Items =
                {
                    _profilesSubMenu,

                    new ToolStripSeparator(),

                    new ToolStripMenuItem("Open Profiles Folder", null, (_, _) =>
                        Process.Start(new ProcessStartInfo
                            {
                                FileName = AppPaths.ProfilesDirectory,
                                UseShellExecute = true
                            })),

                    new ToolStripMenuItem("Reload Configs", null, (_, _)
                        => Reload()),

                    new ToolStripSeparator(),

                    new ToolStripMenuItem("Exit", null, (_, _)
                        => ExitThread())
                }
            },
            Visible = true
        };

        _trayIcon.DoubleClick += (_, _) =>
            Process.Start(new ProcessStartInfo
            {
                FileName = AppPaths.ConfigDirectory,
                UseShellExecute = true
            });

        _trayIcon.MouseClick += (_, e) =>
            { if (e.Button == MouseButtons.Middle) Reload(); };

        _pollTimer = new System.Windows.Forms.Timer { Interval = _config.PollIntervalMs };
        _pollTimer.Tick += (_, _) => ApplyProfile(_activeProfileName);

        RebuildMenuAndHotkeys();
        ApplyProfile(_activeProfileName);
        _pollTimer.Start();
    }

    private void RebuildMenuAndHotkeys()
    {
        foreach (var h in _hotkeyListener) h.Dispose();
        _hotkeyListener.Clear();

        foreach (var (name, profile) in _profilesManager.Profiles)
        {
            if (profile.Hotkey is null) continue;

            _hotkeyListener.Add(new HotkeyListener(
                profile.Hotkey, () => ApplyProfile(name)));
        }

        _profilesSubMenu.DropDownItems.Clear();

        foreach (var name in _profilesManager.Profiles.Keys)
        {
            string displayName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(name);

            var item = new ToolStripMenuItem(displayName)
            {
                Tag = name
            };

            item.Click += (_, _) => ApplyProfile(name);
            _profilesSubMenu.DropDownItems.Add(item);
        }
    }

    private void Reload()
    {
        if (!AppEnvironment.EnsurePrerequisites(_hardwareService)
            || !_profilesManager.TryReload())
            return;

        if (!_profilesManager.Exists(_activeProfileName))
            _activeProfileName = _profilesManager.Exists(_config.StartupProfile)
                ? _config.StartupProfile
                : _profilesManager.Profiles.Keys.First();

        RebuildMenuAndHotkeys();
        ApplyProfile(_activeProfileName);

        AppDialogs<AppInfo>.Info("Reloaded successfully.");
    }

    public void ApplyProfile(string profileName)
    {
        if (!_profilesManager.Exists(profileName))
            return;

        _activeProfileName = profileName;

        var profile = _profilesManager.Get(_activeProfileName);
        if (profile is not null)
            _hardwareService.ApplyProfile(profile);

        foreach (ToolStripMenuItem item in _profilesSubMenu.DropDownItems)
        {
            item.Checked = string.Equals(
                item.Text, _activeProfileName, StringComparison.OrdinalIgnoreCase);
        }
    }

    protected override void ExitThreadCore()
    {
        _pollTimer.Stop();
        _pollTimer.Dispose();

        foreach (var h in _hotkeyListener) h.Dispose();
        _hotkeyListener.Clear();

        _hardwareService.Dispose();

        _trayIcon.Visible = false;
        _trayIcon.Dispose();

        base.ExitThreadCore();
    }
}
