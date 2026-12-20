using UnityEngine;

namespace MalumMenu;

public static class GUIStylePreset
{
    private static GUIStyle _separator;
    private static GUIStyle _darkSeparator;
    private static GUIStyle _normalButton;
    private static GUIStyle _normalToggle;
    private static GUIStyle _flatButton;
    private static GUIStyle _tabButton;
    private static GUIStyle _tabButtonActive;
    private static GUIStyle _tabTitle;
    private static GUIStyle _tabSubtitle;
    private static GUIStyle _brandTitle;
    private static GUIStyle _poweredBy;
    private static GUIStyle _chip;
    private static GUIStyle _hint;

    private static Texture2D _flatButtonTex;

    // Thin accent colored line (tinted by GUI.backgroundColor)
    public static GUIStyle Separator
    {
        get
        {
            if (_separator == null)
            {
                _separator = new GUIStyle(GUI.skin.box)
                {
                    normal = { background = NeonTheme.Line },
                    margin = new RectOffset { top = 4, bottom = 4 },
                    padding = new RectOffset(),
                    border = new RectOffset()
                };
            }

            return _separator;
        }
    }

    // Dim version of the separator
    public static GUIStyle DarkSeparator
    {
        get
        {
            if (_darkSeparator == null)
            {
                _darkSeparator = new GUIStyle(GUI.skin.box)
                {
                    normal = { background = Texture2D.grayTexture },
                    margin = new RectOffset { top = 4, bottom = 4 },
                    padding = new RectOffset(),
                    border = new RectOffset()
                };
            }

            return _darkSeparator;
        }
    }

    public static GUIStyle NormalButton
    {
        get
        {
            if (_normalButton == null)
            {
                _normalButton = new GUIStyle(GUI.skin.button)
                {
                    fontSize = 14
                };
            }

            return _normalButton;
        }
    }

    public static GUIStyle NormalToggle
    {
        get
        {
            if (_normalToggle == null)
            {
                _normalToggle = new GUIStyle(GUI.skin.toggle)
                {
                    fontSize = 14
                };
            }

            return _normalToggle;
        }
    }

    // Used by the small "✕" close buttons of sub-windows
    public static GUIStyle FlatButton
    {
        get
        {
            if (_flatButton == null)
            {
                var style = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontSize = 13,
                    fontStyle = FontStyle.Bold
                };

                style.normal.textColor = NeonTheme.TextDim;
                style.hover.textColor = new Color(1f, 0.35f, 0.45f);

                _flatButtonTex = RoundedHover();
                style.hover.background = _flatButtonTex;
                style.border = UIHelpers.Offset(9, 9, 9, 9);

                _flatButton = style;
            }

            return _flatButton;
        }
    }

    private static Texture2D RoundedHover()
    {
        var tex = new Texture2D(1, 1)
        {
            hideFlags = HideFlags.HideAndDontSave
        };
        tex.SetPixels(new[] { new Color(1f, 0.2f, 0.3f, 0.18f) });
        tex.Apply();
        return tex;
    }

    // Sidebar item (inactive)
    public static GUIStyle TabButton
    {
        get
        {
            if (_tabButton == null)
            {
                _tabButton = new GUIStyle(GUI.skin.button)
                {
                    fontSize = 15,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleLeft,
                    padding = UIHelpers.Offset(12, 8, 0, 0),
                    margin = UIHelpers.Offset(0, 0, 2, 2),
                    border = UIHelpers.Offset(9, 9, 9, 9)
                };

                _tabButton.normal.background = null;
                _tabButton.hover.background = NeonTheme.TabHover;
                _tabButton.active.background = NeonTheme.TabHover;
                _tabButton.normal.textColor = NeonTheme.TextDim;
                _tabButton.hover.textColor = Color.white;
                _tabButton.active.textColor = Color.white;
            }

            return _tabButton;
        }
    }

    // Sidebar item (selected): glowing neon outline
    public static GUIStyle TabButtonActive
    {
        get
        {
            if (_tabButtonActive == null)
            {
                _tabButtonActive = new GUIStyle(TabButton);
                _tabButtonActive.border = UIHelpers.Offset(12, 12, 12, 12);
                _tabButtonActive.normal.background = NeonTheme.TabActive;
                _tabButtonActive.hover.background = NeonTheme.TabActive;
                _tabButtonActive.active.background = NeonTheme.TabActive;
                _tabButtonActive.normal.textColor = Color.white;
                _tabButtonActive.hover.textColor = Color.white;
            }

            return _tabButtonActive;
        }
    }

    public static GUIStyle TabTitle
    {
        get
        {
            if (_tabTitle == null)
            {
                _tabTitle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 20,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleLeft,
                };
                _tabTitle.normal.textColor = Color.white;
            }

            return _tabTitle;
        }
    }

    public static GUIStyle TabSubtitle
    {
        get
        {
            if (_tabSubtitle == null)
            {
                _tabSubtitle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 16,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleLeft,
                };
                _tabSubtitle.normal.textColor = NeonTheme.AccentLight;
            }

            return _tabSubtitle;
        }
    }

    // "MalumMenu" brand text in the header
    public static GUIStyle BrandTitle
    {
        get
        {
            if (_brandTitle == null)
            {
                _brandTitle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 22,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleLeft,
                };
            }

            _brandTitle.normal.textColor = NeonTheme.AccentLight;
            return _brandTitle;
        }
    }

    // "Powered by lghol" text next to the brand
    public static GUIStyle PoweredBy
    {
        get
        {
            if (_poweredBy == null)
            {
                _poweredBy = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 12,
                    fontStyle = FontStyle.Italic,
                    alignment = TextAnchor.LowerLeft,
                };
            }

            _poweredBy.normal.textColor = NeonTheme.TextDim;
            return _poweredBy;
        }
    }

    // Rounded badge (version)
    public static GUIStyle Chip
    {
        get
        {
            if (_chip == null)
            {
                _chip = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 12,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter,
                    border = UIHelpers.Offset(10, 10, 10, 10),
                    padding = UIHelpers.Offset(10, 10, 2, 2)
                };
                _chip.normal.background = NeonTheme.Chip;
            }

            _chip.normal.textColor = NeonTheme.AccentLight;
            return _chip;
        }
    }

    // Small dim helper text
    public static GUIStyle Hint
    {
        get
        {
            if (_hint == null)
            {
                _hint = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 11,
                    alignment = TextAnchor.MiddleLeft,
                };
                _hint.normal.textColor = NeonTheme.TextDim;
            }

            return _hint;
        }
    }
}
