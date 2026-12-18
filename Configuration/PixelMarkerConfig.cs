namespace YuyuLines.Configuration;

/// <summary>A pixel drawn on the ground under an enemy.</summary>
[Serializable]
internal abstract class PixelMarkerConfig
{
    public bool Enabled { get; set; }
    public Vector4 Color { get; set; }
    public float Size { get; set; } = 3f; // pixels

    public void CopyFrom(PixelMarkerConfig other)
    {
        Enabled = other.Enabled;
        Color = other.Color;
        Size = other.Size;
    }
}

/// <summary>Pixel under the current hostile target.</summary>
[Serializable]
internal class TargetMarkerConfig : PixelMarkerConfig
{
    public TargetMarkerConfig() => Color = new Vector4(1f, 0f, 0f, 1f); // Red
}

/// <summary>Pixels under every other hostile enemy.</summary>
[Serializable]
internal class EnemyListConfig : PixelMarkerConfig
{
    public EnemyListConfig() => Color = new Vector4(1f, 0.4f, 0.6f, 1f); // Pink
}
