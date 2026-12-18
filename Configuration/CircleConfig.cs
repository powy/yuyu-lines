namespace YuyuLines.Configuration;

/// <summary>A range ring drawn on the ground around the player.</summary>
[Serializable]
internal class CircleConfig
{
    private static readonly (float Radius, Vector4 Color)[] Defaults =
    [
        (3f, new Vector4(0.5f, 0.0f, 0.5f, 1f)),  // Purple
        (5f, new Vector4(0.0f, 0.5f, 1.0f, 1f)),  // Blue
        (15f, new Vector4(0.0f, 1.0f, 0.0f, 1f)), // Green
        (25f, new Vector4(1.0f, 1.0f, 0.0f, 1f)), // Yellow
        (30f, new Vector4(1.0f, 0.0f, 0.0f, 1f)), // Red
    ];

    public static int Count => Defaults.Length;

    public bool Enabled { get; set; } = true;
    public float Radius { get; set; }
    public Vector4 Color { get; set; }
    public float Thickness { get; set; } = 2f;

    public static CircleConfig CreateDefault(int index) => new()
    {
        Radius = Defaults[index].Radius,
        Color = Defaults[index].Color,
    };

    public static List<CircleConfig> CreateDefaults() =>
        Enumerable.Range(0, Count).Select(CreateDefault).ToList();

    public CircleConfig Clone() => (CircleConfig)MemberwiseClone();
}
