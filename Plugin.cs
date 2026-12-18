using Dalamud.Game.Command;
using Pictomancy;
using YuyuLines.Drawing;
using YuyuLines.Windows;

namespace YuyuLines;

public sealed class Plugin : IDalamudPlugin
{
    private const string ToggleCommand = "/yl";
    private const string SettingsCommand = "/yuyulines";
    private const string ChatPrefix = "[yuyu-lines] ";

    private readonly WindowSystem windowSystem = new("YuyuLines");
    private readonly ConfigWindow configWindow;
    private uint currentJob;

    internal Config Config { get; }
    internal Profile CurrentProfile { get; set; }

    public Plugin(IDalamudPluginInterface pluginInterface)
    {
        pluginInterface.Create<Services>();

        Config = pluginInterface.GetPluginConfig() as Config ?? new Config();
        Config.Migrate();
        SaveConfig();
        CurrentProfile = Config.DefaultProfile;

        PictoService.Initialize(pluginInterface);

        configWindow = new ConfigWindow(this);
        windowSystem.AddWindow(configWindow);
        windowSystem.AddWindow(new OverlayWindow(this));

        pluginInterface.UiBuilder.Draw += windowSystem.Draw;
        pluginInterface.UiBuilder.OpenConfigUi += ToggleConfigWindow;
        Services.Framework.Update += OnFrameworkUpdate;

        Services.Commands.AddHandler(ToggleCommand, new CommandInfo(OnToggleCommand)
        {
            HelpMessage = "Show/hide the circles. '/yl profile <name>' switches profile.",
        });
        Services.Commands.AddHandler(SettingsCommand, new CommandInfo((_, _) => ToggleConfigWindow())
        {
            HelpMessage = "Open the yuyu-lines settings.",
        });
    }

    public void Dispose()
    {
        Services.Commands.RemoveHandler(ToggleCommand);
        Services.Commands.RemoveHandler(SettingsCommand);

        Services.Framework.Update -= OnFrameworkUpdate;
        Services.PluginInterface.UiBuilder.OpenConfigUi -= ToggleConfigWindow;
        Services.PluginInterface.UiBuilder.Draw -= windowSystem.Draw;

        windowSystem.RemoveAllWindows();
        PictoService.Dispose();
    }

    internal void SaveConfig() => Services.PluginInterface.SavePluginConfig(Config);

    internal static void Print(string message) => Services.Chat.Print(ChatPrefix + message);

    private void ToggleConfigWindow() => configWindow.Toggle();

    private void OnToggleCommand(string command, string args)
    {
        var parts = args.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 2 && parts[0].Equals("profile", StringComparison.OrdinalIgnoreCase))
        {
            SwitchProfileByName(parts[1].Trim());
            return;
        }

        Config.TriggerEnabled = !Config.TriggerEnabled;
        SaveConfig();
        Print($"Circles {(Config.TriggerEnabled ? "on" : "off")} (profile: {CurrentProfile.Name})");
    }

    private void SwitchProfileByName(string name)
    {
        var profile = Config.Profiles.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (profile == null)
        {
            Print($"Profile '{name}' not found.");
            return;
        }

        CurrentProfile = profile;
        Print($"Switched to profile: {profile.Name}");
    }

    /// <summary>Switches to the profile bound to the player's job whenever the job changes.</summary>
    private void OnFrameworkUpdate(IFramework framework)
    {
        var player = Services.Objects.LocalPlayer;
        if (player == null) return;

        var job = player.ClassJob.RowId;
        if (job == currentJob) return;

        var isFirstDetection = currentJob == 0;
        currentJob = job;

        var profile = Config.ProfileForJob(job) ?? Config.DefaultProfile;
        if (profile == CurrentProfile) return;

        CurrentProfile = profile;
        if (!isFirstDetection)
            Print($"Switched to profile: {profile.Name}");
    }
}
