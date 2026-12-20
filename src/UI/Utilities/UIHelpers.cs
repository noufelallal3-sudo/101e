using UnityEngine;

namespace MalumMenu;

public static class UIHelpers
{
    // Applies the neon skin + accent color (config color or RGB mode). Called before every window is drawn
    public static void ApplyUIColor()
    {
        NeonTheme.Apply();
    }
}
