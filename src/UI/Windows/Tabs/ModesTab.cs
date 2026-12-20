using UnityEngine;

namespace MalumMenu;

public class ModesTab : ITab
{
    public string name => "Modes";
    public Texture2D icon => Assets.TabIcons.Modes;

    public void Draw()
    {
        GUILayout.BeginVertical(GUILayout.Width(MenuUI.windowWidth * 0.425f));

        DrawGeneral();

        GUILayout.EndVertical();
    }

    private void DrawGeneral()
    {
        CheatToggles.rgbMode = GUILayout.Toggle(CheatToggles.rgbMode, " RGB Mode");

        CheatToggles.stealthMode = GUILayout.Toggle(CheatToggles.stealthMode, " Stealth Mode");

        CheatToggles.panicMode = GUILayout.Toggle(CheatToggles.panicMode, " Panic Mode");

        GUILayout.Space(10f);

        // Hides all MalumMenu windows and on-screen text so nothing shows in streams or recordings
        if (GUILayout.Button(" Hide UI (Stream Safe)", GUIStylePreset.NormalButton))
        {
            MalumMenu.isUIHidden = true;
        }

        GUILayout.Label("Press " + MalumMenu.hideUIKeybind.Value + " or " + MalumMenu.menuKeybind.Value + " to bring it back");
    }
}
