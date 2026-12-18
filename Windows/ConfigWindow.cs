using Dalamud.Interface.Utility.Raii;
using ClassJob = Lumina.Excel.Sheets.ClassJob;

namespace YuyuLines.Windows;

internal sealed class ConfigWindow : Window
{
    private const string NewProfilePopup = "New profile";
    private const string DeleteProfilePopup = "Delete profile";
    private const string JobConflictPopup = "Job already assigned";
    private static readonly Vector2 PopupButtonSize = new(120, 0);

    private readonly Plugin plugin;
    private List<(uint Id, string Name)> jobs;

    // Popups are opened at the end of Draw so they share one ID scope,
    // no matter which tab requested them.
    private string pendingPopup;
    private string newProfileName = "";
    private uint conflictJobId;
    private Profile conflictOwner;

    private bool changed;

    public ConfigWindow(Plugin plugin) : base("yuyu-lines settings###YuyuLinesConfig")
    {
        this.plugin = plugin;
        Size = new Vector2(550, 700);
        SizeCondition = ImGuiCond.FirstUseEver;
    }

    private Config Config => plugin.Config;

    private Profile Profile
    {
        get => plugin.CurrentProfile;
        set => plugin.CurrentProfile = value;
    }

    public override void Draw()
    {
        changed = false;

        var enabled = Config.TriggerEnabled;
        if (ImGui.Checkbox("Show circles", ref enabled))
            Set(() => Config.TriggerEnabled = enabled);

        ImGui.Separator();
        DrawProfileBar();
        ImGui.Separator();

        if (ImGui.BeginTabBar("Tabs"))
        {
            DrawTab("Circles", DrawCirclesTab);
            DrawTab("Markers", DrawMarkersTab);
            DrawTab("Profile", DrawProfileTab);
            ImGui.EndTabBar();
        }

        DrawPopups();

        if (changed)
            plugin.SaveConfig();
    }

    private void Set(Action apply)
    {
        apply();
        changed = true;
    }

    private static void DrawTab(string label, Action draw)
    {
        if (!ImGui.BeginTabItem(label)) return;
        ImGui.Spacing();
        draw();
        ImGui.EndTabItem();
    }

    private void DrawProfileBar()
    {
        ImGui.AlignTextToFramePadding();
        ImGui.Text("Profile:");
        ImGui.SameLine();
        ImGui.SetNextItemWidth(200);
        if (ImGui.BeginCombo("##Profile", Profile.Name))
        {
            foreach (var profile in Config.Profiles)
            {
                if (ImGui.Selectable($"{profile.Name}##{profile.GUID}", profile == Profile))
                    Profile = profile;
            }
            ImGui.EndCombo();
        }

        ImGui.SameLine();
        if (ImGui.Button("New"))
        {
            newProfileName = "";
            pendingPopup = NewProfilePopup;
        }

        ImGui.SameLine();
        if (ImGui.Button("Clone"))
            AddProfile(Profile.Clone($"{Profile.Name} (copy)"));

        ImGui.SameLine();
        using (ImRaii.Disabled(Profile.IsDefault))
        {
            if (ImGui.Button("Delete"))
                pendingPopup = DeleteProfilePopup;
        }
        if (Profile.IsDefault && ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip("The default profile cannot be deleted.");
    }

    private void DrawCirclesTab()
    {
        for (var i = 0; i < Profile.Circles.Count; i++)
        {
            if (i > 0)
                ImGui.Separator();
            DrawCircle(i, Profile.Circles[i]);
        }
    }

    private void DrawCircle(int index, CircleConfig circle)
    {
        using var id = ImRaii.PushId(index);

        ImGui.TextColored(circle.Color with { W = 1f }, $"Circle {index + 1}");

        var enabled = circle.Enabled;
        if (ImGui.Checkbox("Enabled", ref enabled))
            Set(() => circle.Enabled = enabled);

        var radius = circle.Radius;
        if (ImGui.SliderFloat("Radius (yalms)", ref radius, 0.5f, 30f))
            Set(() => circle.Radius = radius);

        var color = circle.Color;
        if (ImGui.ColorEdit4("Color", ref color))
            Set(() => circle.Color = color);

        var thickness = circle.Thickness;
        if (ImGui.SliderFloat("Thickness", ref thickness, 0.5f, 10f))
            Set(() => circle.Thickness = thickness);
    }

    private void DrawMarkersTab()
    {
        DrawMarker("Target marker", "A pixel under your current hostile target.", Profile.TargetMarker);
        ImGui.Separator();
        DrawMarker("Enemy pixels", "A pixel under every other hostile enemy. Use them to see which enemies are inside your range circles.", Profile.EnemyList);
    }

    private void DrawMarker(string title, string description, PixelMarkerConfig marker)
    {
        using var id = ImRaii.PushId(title);

        ImGui.TextColored(marker.Color with { W = 1f }, title);
        ImGui.TextWrapped(description);

        var enabled = marker.Enabled;
        if (ImGui.Checkbox("Enabled", ref enabled))
            Set(() => marker.Enabled = enabled);

        var color = marker.Color;
        if (ImGui.ColorEdit4("Color", ref color))
            Set(() => marker.Color = color);

        var size = marker.Size;
        if (ImGui.SliderFloat("Size (pixels)", ref size, 1f, 10f))
            Set(() => marker.Size = size);
    }

    private void DrawProfileTab()
    {
        var name = Profile.Name;
        if (ImGui.InputText("Name", ref name, 100) && !string.IsNullOrWhiteSpace(name))
            Set(() => Profile.Name = name);

        if (Profile.IsDefault)
        {
            ImGui.TextColored(new Vector4(0f, 1f, 0f, 1f), "This is the default profile.");
        }
        else if (ImGui.Button("Make default"))
        {
            Set(() => Config.Profiles.ForEach(p => p.IsDefault = p == Profile));
        }

        ImGui.Separator();
        ImGui.TextColored(new Vector4(1f, 1f, 0.5f, 1f), "Jobs");
        ImGui.TextWrapped("Switch to this profile automatically when you change to one of these jobs. "
                          + "Jobs not assigned to any profile use the default profile.");
        ImGui.Spacing();

        foreach (var (jobId, jobName) in GetJobs())
        {
            var owner = Config.ProfileForJob(jobId);
            var assigned = owner == Profile;
            if (!ImGui.Checkbox($"{jobName}##job{jobId}", ref assigned))
                continue;

            if (!assigned)
                Set(() => Config.JobProfiles.Remove(jobId));
            else if (owner == null)
                Set(() => Config.JobProfiles[jobId] = Profile.GUID);
            else
            {
                conflictJobId = jobId;
                conflictOwner = owner;
                pendingPopup = JobConflictPopup;
            }
        }
    }

    private List<(uint Id, string Name)> GetJobs() =>
        jobs ??= Services.Data.GetExcelSheet<ClassJob>()
            .Where(job => job.RowId != 0 && job.JobIndex != 0)
            .Select(job => (job.RowId, job.Name.ToString()))
            .Where(job => !string.IsNullOrEmpty(job.Item2))
            .ToList();

    private void AddProfile(Profile profile)
    {
        Config.Profiles.Add(profile);
        Profile = profile;
        changed = true;
    }

    private void DeleteProfile(Profile profile)
    {
        foreach (var jobId in Config.JobProfiles.Where(kv => kv.Value == profile.GUID).Select(kv => kv.Key).ToList())
            Config.JobProfiles.Remove(jobId);

        Config.Profiles.Remove(profile);
        if (Profile == profile)
            Profile = Config.DefaultProfile;
        changed = true;
    }

    private void DrawPopups()
    {
        if (pendingPopup != null)
        {
            ImGui.OpenPopup(pendingPopup);
            pendingPopup = null;
        }

        DrawModal(NewProfilePopup, "Create", () =>
        {
            ImGui.InputText("Name", ref newProfileName, 100);
        }, () =>
        {
            var name = string.IsNullOrWhiteSpace(newProfileName)
                ? $"Profile {Config.Profiles.Count + 1}"
                : newProfileName.Trim();
            AddProfile(new Profile { Name = name });
        });

        DrawModal(DeleteProfilePopup, "Delete", () =>
        {
            ImGui.Text($"Delete profile '{Profile.Name}'?");
        }, () => DeleteProfile(Profile));

        DrawModal(JobConflictPopup, "Move", () =>
        {
            ImGui.Text($"This job is assigned to '{conflictOwner?.Name}'.");
            ImGui.Text($"Move it to '{Profile.Name}'?");
        }, () => Config.JobProfiles[conflictJobId] = Profile.GUID);
    }

    private void DrawModal(string name, string confirmLabel, Action body, Action onConfirm)
    {
        if (!ImGui.BeginPopupModal(name, ImGuiWindowFlags.AlwaysAutoResize)) return;

        body();
        ImGui.Spacing();

        if (ImGui.Button(confirmLabel, PopupButtonSize))
        {
            onConfirm();
            changed = true;
            ImGui.CloseCurrentPopup();
        }

        ImGui.SameLine();
        if (ImGui.Button("Cancel", PopupButtonSize))
            ImGui.CloseCurrentPopup();

        ImGui.EndPopup();
    }
}
