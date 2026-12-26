using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace SimonSieur;

public class ConfigWindow : Window
{
    private readonly SimonSieurPlugin _plugin;

    public ConfigWindow(SimonSieurPlugin plugin)
        : base("Si Monsieur", ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoCollapse)
    {
        _plugin = plugin;
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(250, 0),
            MaximumSize = new Vector2(500, 300),
        };
    }

    public override void Draw()
    {
        var forcedYes = _plugin.Configuration.ForcedYes;
        if (ImGui.Checkbox("Forced Yes", ref forcedYes))
        {
            _plugin.Configuration.ForcedYes = forcedYes;
            _plugin.SaveConfiguration();
        }

        ImGui.TextDisabled("When enabled, every Yes/No dialog is auto-confirmed.");

        ImGui.Separator();

        var undimArmoury = _plugin.Configuration.UndimArmoury;
        if (ImGui.Checkbox("Never dim Armoury Chest items", ref undimArmoury))
        {
            _plugin.Configuration.UndimArmoury = undimArmoury;
            _plugin.SaveConfiguration();
        }

        ImGui.TextDisabled("Keeps every Armoury Chest icon at full brightness, including in equip mode.");
    }
}
