namespace YuyuLines.Configuration;

/// <summary>A dot drawn on the ground under an enemy.</summary>
[Serializable]
internal abstract class DotMarkerConfig
{
    public bool Enabled { get; set; }
    public Vector4 Color { get; set; }
    public float Size { get; set; } = 3f; // pixels

    public void CopyFrom(DotMarkerConfig other)
    {
        Enabled = other.Enabled;
        Color = other.Color;
        Size = other.Size;
    }
}

/// <summary>Dot under the current hostile target.</summary>
[Serializable]
internal class TargetMarkerConfig : DotMarkerConfig
{
    public TargetMarkerConfig() => Color = new Vector4(1f, 0f, 0f, 1f); // Red
}

/// <summary>Dots under every other hostile enemy.</summary>
[Serializable]
internal class EnemyListConfig : DotMarkerConfig
{
    public EnemyListConfig() => Color = new Vector4(1f, 0.4f, 0.6f, 1f); // Pink
}
