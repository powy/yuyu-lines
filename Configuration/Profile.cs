using Newtonsoft.Json;

namespace YuyuLines.Configuration;

/// <summary>A named set of circles and markers that can be bound to jobs.</summary>
[Serializable]
internal class Profile
{
    public string Name { get; set; } = "Default";
    public string GUID { get; set; } = Guid.NewGuid().ToString();
    public bool IsDefault { get; set; }

    // Replace, not append: otherwise the saved list is added to the defaults.
    [JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
    public List<CircleConfig> Circles { get; set; } = CircleConfig.CreateDefaults();

    public TargetMarkerConfig TargetMarker { get; set; } = new();
    public EnemyListConfig EnemyList { get; set; } = new();

    // Config v2 stored circles as Circle1..Circle5. These setters read them
    // into Circles; having no getter, they are never written back.
    [JsonProperty] private CircleConfig Circle1 { set => SetCircle(0, value); }
    [JsonProperty] private CircleConfig Circle2 { set => SetCircle(1, value); }
    [JsonProperty] private CircleConfig Circle3 { set => SetCircle(2, value); }
    [JsonProperty] private CircleConfig Circle4 { set => SetCircle(3, value); }
    [JsonProperty] private CircleConfig Circle5 { set => SetCircle(4, value); }

    internal void SetCircle(int index, CircleConfig circle)
    {
        Normalize();
        if (circle != null)
            Circles[index] = circle;
    }

    /// <summary>Repairs missing or short data, e.g. from a hand-edited config.</summary>
    public void Normalize()
    {
        Circles ??= [];
        for (var i = 0; i < Circles.Count; i++)
            Circles[i] ??= CircleConfig.CreateDefault(i % CircleConfig.Count);
        while (Circles.Count < CircleConfig.Count)
            Circles.Add(CircleConfig.CreateDefault(Circles.Count));

        TargetMarker ??= new();
        EnemyList ??= new();
    }

    /// <summary>Deep copy with a new name and identity; never the default.</summary>
    public Profile Clone(string name)
    {
        var copy = new Profile
        {
            Name = name,
            Circles = Circles.Select(c => c.Clone()).ToList(),
        };
        copy.TargetMarker.CopyFrom(TargetMarker);
        copy.EnemyList.CopyFrom(EnemyList);
        return copy;
    }
}
