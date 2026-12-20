using UnityEngine;

namespace MalumMenu;

public static class UIHelpers
{
    // Applies the neon skin + accent color (config color or RGB mode). Called before every window is drawn
    public static void ApplyUIColor()
    {
        NeonTheme.Apply();
    }

    // IL2CPP interop's RectOffset has no (left, right, top, bottom) constructor, so set the fields via an initializer
    public static RectOffset Offset(int left, int right, int top, int bottom)
    {
        return new RectOffset { left = left, right = right, top = top, bottom = bottom };
    }
}
