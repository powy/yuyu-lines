// The full-screen, click-through overlay window setup is adapted from
// Avarice (https://github.com/PunishXIV/Avarice), Copyright (c) 2023 Puni.sh,
// BSD 3-Clause License. See THIRD-PARTY-NOTICES.md.

using Dalamud.Game.ClientState.Objects.Enums;
using Dalamud.Game.ClientState.Objects.Types;
using Dalamud.Interface.Utility;
using Pictomancy;

namespace YuyuLines.Drawing;

/// <summary>Invisible full-screen window that draws circles and markers in the game world.</summary>
internal sealed class OverlayWindow : Window
{
    private static readonly PctDrawHints DrawHints = new(autoDraw: true, clipNativeUI: true);

    private readonly Plugin plugin;

    public OverlayWindow(Plugin plugin)
        : base("yuyu-lines overlay",
               ImGuiWindowFlags.NoInputs
               | ImGuiWindowFlags.NoTitleBar
               | ImGuiWindowFlags.NoScrollbar
               | ImGuiWindowFlags.NoBackground
               | ImGuiWindowFlags.AlwaysUseWindowPadding
               | ImGuiWindowFlags.NoSavedSettings
               | ImGuiWindowFlags.NoFocusOnAppearing,
               forceMainWindow: true)
    {
        this.plugin = plugin;
        IsOpen = true;
        RespectCloseHotkey = false;
    }

    public override bool DrawConditions() =>
        plugin.Config.TriggerEnabled
        && Services.ClientState.IsLoggedIn
        && Services.Objects.LocalPlayer != null;

    public override void PreDraw()
    {
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, Vector2.Zero);
        ImGuiHelpers.SetNextWindowPosRelativeMainViewport(Vector2.Zero);
        ImGui.SetNextWindowSize(ImGuiHelpers.MainViewport.Size);
    }

    public override void PostDraw() => ImGui.PopStyleVar();

    public override void Draw()
    {
        var player = Services.Objects.LocalPlayer;
        if (player == null) return;

        var profile = plugin.CurrentProfile;
        using var drawList = PictoService.Draw(ImGui.GetWindowDrawList(), DrawHints);
        if (drawList == null) return;

        foreach (var circle in profile.Circles.Where(c => c.Enabled))
            drawList.AddCircle(player.Position, circle.Radius, ToU32(circle.Color), thickness: circle.Thickness);

        var target = Services.Targets.Target;

        if (profile.TargetMarker.Enabled && IsHostile(target))
            DrawPixel(drawList, target, profile.TargetMarker);

        if (profile.EnemyList.Enabled)
        {
            foreach (var enemy in Services.Objects.Where(IsHostile))
            {
                if (enemy.GameObjectId != target?.GameObjectId)
                    DrawPixel(drawList, enemy, profile.EnemyList);
            }
        }
    }

    private static bool IsHostile(IGameObject obj) =>
        obj is IBattleNpc npc && npc.StatusFlags.HasFlag(StatusFlags.Hostile);

    private static void DrawPixel(PctDrawList drawList, IGameObject obj, PixelMarkerConfig marker) =>
        drawList.AddDot(obj.Position, marker.Size, ToU32(marker.Color));

    private static uint ToU32(Vector4 color) => ImGui.ColorConvertFloat4ToU32(color);
}
