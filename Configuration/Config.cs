using Dalamud.Configuration;
using Newtonsoft.Json;

namespace YuyuLines.Configuration;

[Serializable]
internal class Config : IPluginConfiguration
{
    private const int CurrentVersion = 3;

    public int Version { get; set; } = CurrentVersion;
    public bool TriggerEnabled { get; set; }

    [JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
    public List<Profile> Profiles { get; set; } = [];

    /// <summary>ClassJob row id → profile GUID.</summary>
    public Dictionary<uint, string> JobProfiles { get; set; } = [];

    [JsonIgnore]
    public Profile DefaultProfile => Profiles.First(p => p.IsDefault);

    public Profile FindProfile(string guid) => Profiles.FirstOrDefault(p => p.GUID == guid);

    public Profile ProfileForJob(uint jobId) =>
        JobProfiles.TryGetValue(jobId, out var guid) ? FindProfile(guid) : null;

    /// <summary>Upgrades older configs and guarantees one default profile.</summary>
    public void Migrate()
    {
        Profiles ??= [];
        Profiles.RemoveAll(p => p == null);
        JobProfiles ??= [];

        if (Profiles.Count == 0)
            Profiles.Add(legacyProfile ?? new Profile());
        legacyProfile = null;

        foreach (var profile in Profiles)
            profile.Normalize();

        if (Profiles.Count(p => p.IsDefault) != 1)
        {
            var first = Profiles.FirstOrDefault(p => p.IsDefault) ?? Profiles[0];
            Profiles.ForEach(p => p.IsDefault = p == first);
        }

        Version = CurrentVersion;
    }

    // Config v1 stored a single set of circles and markers on the config
    // itself. These write-only setters collect them into the first profile.
    private Profile legacyProfile;
    private Profile Legacy => legacyProfile ??= new Profile { IsDefault = true };

    [JsonProperty] private CircleConfig Circle1 { set => Legacy.SetCircle(0, value); }
    [JsonProperty] private CircleConfig Circle2 { set => Legacy.SetCircle(1, value); }
    [JsonProperty] private CircleConfig Circle3 { set => Legacy.SetCircle(2, value); }
    [JsonProperty] private CircleConfig Circle4 { set => Legacy.SetCircle(3, value); }
    [JsonProperty] private CircleConfig Circle5 { set => Legacy.SetCircle(4, value); }
    [JsonProperty] private TargetMarkerConfig TargetMarker { set => Legacy.TargetMarker = value; }
    [JsonProperty] private EnemyListConfig EnemyList { set => Legacy.EnemyList = value; }
}
