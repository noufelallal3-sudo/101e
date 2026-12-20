using UnityEngine;

namespace MalumMenu;

// Modern neon theme for every IMGUI window.
// All textures are generated at runtime (no extra asset files) and authored in neutral
// white / gray tones. GUI.backgroundColor is set to the accent color so the whole UI is tinted by it.
public static class NeonTheme
{
    public static readonly Color DefaultAccent = new(0f, 0.94f, 1f, 1f); // Neon cyan

    public static Color Accent { get; private set; } = DefaultAccent;
    public static Color AccentLight { get; private set; } = Color.white;

    public static readonly Color TextNormal = new(0.82f, 0.87f, 0.92f, 1f);
    public static readonly Color TextDim = new(0.52f, 0.58f, 0.66f, 1f);

    private static GUISkin _skin;

    // Window
    public static Texture2D WindowTex;
    // Panels (GUI.skin.box)
    public static Texture2D PanelTex;
    // Buttons
    public static Texture2D BtnNormal, BtnHover, BtnActive;
    // Sidebar tab buttons
    public static Texture2D TabHover, TabActive;
    // Toggle switches
    public static Texture2D SwitchOff, SwitchOffHover, SwitchOn, SwitchOnHover;
    // Sliders
    public static Texture2D SliderTrack, SliderThumb, SliderThumbHover;
    // Scrollbars
    public static Texture2D ScrollTrack, ScrollThumb;
    // Text fields
    public static Texture2D FieldNormal, FieldFocus;
    // Thin accent line used by separators
    public static Texture2D Line;
    // Small rounded chip (version / powered-by badge)
    public static Texture2D Chip;

    // ───────────────────────── Drawing helpers ─────────────────────────

    private sealed class Canvas
    {
        private readonly int _w;
        private readonly int _h;
        private readonly Color[] _px;

        public Canvas(int w, int h)
        {
            _w = w;
            _h = h;
            _px = new Color[w * h];
            // White transparent base avoids dark fringes when the texture is filtered
            for (var i = 0; i < _px.Length; i++) _px[i] = new Color(1f, 1f, 1f, 0f);
        }

        private static float SdRound(float x, float y, float cx, float cy, float hw, float hh, float r)
        {
            var qx = Mathf.Abs(x - cx) - (hw - r);
            var qy = Mathf.Abs(y - cy) - (hh - r);
            var ox = Mathf.Max(qx, 0f);
            var oy = Mathf.Max(qy, 0f);
            return Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
        }

        private void Over(int i, Color c)
        {
            if (c.a <= 0f) return;

            var d = _px[i];
            var a = c.a + d.a * (1f - c.a);
            if (a <= 0f) return;

            _px[i] = new Color(
                (c.r * c.a + d.r * d.a * (1f - c.a)) / a,
                (c.g * c.a + d.g * d.a * (1f - c.a)) / a,
                (c.b * c.a + d.b * d.a * (1f - c.a)) / a,
                a);
        }

        public Canvas Fill(float cx, float cy, float hw, float hh, float r, Color c)
        {
            for (var y = 0; y < _h; y++)
            {
                for (var x = 0; x < _w; x++)
                {
                    var d = SdRound(x + 0.5f, y + 0.5f, cx, cy, hw, hh, r);
                    var cov = Mathf.Clamp01(0.5f - d);
                    if (cov > 0f) Over(y * _w + x, new Color(c.r, c.g, c.b, c.a * cov));
                }
            }

            return this;
        }

        public Canvas Stroke(float cx, float cy, float hw, float hh, float r, float width, Color c)
        {
            for (var y = 0; y < _h; y++)
            {
                for (var x = 0; x < _w; x++)
                {
                    var d = SdRound(x + 0.5f, y + 0.5f, cx, cy, hw, hh, r);
                    var ring = Mathf.Abs(d + width * 0.5f) - width * 0.5f;
                    var cov = Mathf.Clamp01(0.5f - ring);
                    if (cov > 0f) Over(y * _w + x, new Color(c.r, c.g, c.b, c.a * cov));
                }
            }

            return this;
        }

        public Canvas Glow(float cx, float cy, float hw, float hh, float r, float spread, Color c)
        {
            for (var y = 0; y < _h; y++)
            {
                for (var x = 0; x < _w; x++)
                {
                    var d = SdRound(x + 0.5f, y + 0.5f, cx, cy, hw, hh, r);
                    var a = c.a * Mathf.Exp(-Mathf.Max(d, 0f) / spread);
                    if (a > 0.003f) Over(y * _w + x, new Color(c.r, c.g, c.b, a));
                }
            }

            return this;
        }

        public Texture2D ToTexture()
        {
            var tex = new Texture2D(_w, _h, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            tex.SetPixels(_px);
            tex.Apply();
            return tex;
        }
    }

    private static Color Gray(float v, float a = 1f) => new(v, v, v, a);

    // Rounded rectangle with optional outer glow, centered in its canvas
    private static Texture2D RoundRect(int size, float margin, float radius, Color fill, float borderW, Color border, float glowSpread = 0f, Color? glowColor = null)
    {
        var c = new Canvas(size, size);
        var half = size / 2f;
        var hw = half - margin;

        if (glowSpread > 0f && glowColor.HasValue)
            c.Glow(half, half, hw, hw, radius, glowSpread, glowColor.Value);

        c.Fill(half, half, hw, hw, radius, fill);

        if (borderW > 0f && border.a > 0f)
            c.Stroke(half, half, hw, hw, radius, borderW, border);

        return c.ToTexture();
    }

    // Toggle switch: pill on the left side of a 50x24 canvas
    private static Texture2D MakeSwitch(bool on, bool hover)
    {
        var c = new Canvas(50, 24);
        const float cx = 22f, cy = 12f, hw = 19f, hh = 9f;

        if (on)
        {
            c.Glow(cx, cy, hw, hh, hh, 2.2f, Gray(1f, hover ? 0.75f : 0.55f));
            c.Fill(cx, cy, hw, hh, hh, Gray(hover ? 0.88f : 0.78f));
            c.Stroke(cx, cy, hw, hh, hh, 1.2f, Gray(1f));
            c.Fill(cx + 10f, cy, 6f, 6f, 6f, Gray(0.05f)); // Knob (right)
        }
        else
        {
            c.Fill(cx, cy, hw, hh, hh, Gray(hover ? 0.16f : 0.11f));
            c.Stroke(cx, cy, hw, hh, hh, 1.2f, Gray(1f, hover ? 0.85f : 0.40f));
            c.Fill(cx - 10f, cy, 6f, 6f, 6f, Gray(hover ? 0.85f : 0.55f)); // Knob (left)
        }

        return c.ToTexture();
    }

    private static Texture2D MakeThumb(bool hover)
    {
        var c = new Canvas(20, 20);
        c.Glow(10f, 10f, 6.5f, 6.5f, 6.5f, 1.8f, Gray(1f, hover ? 0.9f : 0.6f));
        c.Fill(10f, 10f, 6.5f, 6.5f, 6.5f, Gray(1f));
        return c.ToTexture();
    }

    // ───────────────────────── Build ─────────────────────────

    private static void BuildTextures()
    {
        // Window: dark glass body, neon border and soft outer glow (9-slice border: 25)
        WindowTex = RoundRect(52, 6f, 12f, new Color(0.035f, 0.04f, 0.06f, 0.97f), 1.6f, Gray(1f, 0.95f), 2.2f, Gray(1f, 0.38f));

        PanelTex = RoundRect(22, 0.5f, 9f, new Color(0.075f, 0.085f, 0.11f, 0.78f), 1f, Gray(1f, 0.28f));

        BtnNormal = RoundRect(22, 0.5f, 8f, Gray(0.15f), 1f, Gray(1f, 0.45f));
        BtnHover = RoundRect(22, 0.5f, 8f, Gray(0.26f), 1f, Gray(1f, 0.95f));
        BtnActive = RoundRect(22, 0.5f, 8f, Gray(0.40f), 1.4f, Gray(1f));

        TabHover = RoundRect(22, 0.5f, 8f, Gray(1f, 0.09f), 0f, Gray(1f, 0f));
        TabActive = RoundRect(26, 3f, 8f, Gray(1f, 0.17f), 1.2f, Gray(1f, 0.95f), 2f, Gray(1f, 0.35f));

        SwitchOff = MakeSwitch(false, false);
        SwitchOffHover = MakeSwitch(false, true);
        SwitchOn = MakeSwitch(true, false);
        SwitchOnHover = MakeSwitch(true, true);

        SliderTrack = RoundRect(16, 0f, 4f, Gray(0.2f), 1f, Gray(1f, 0.35f));
        SliderThumb = MakeThumb(false);
        SliderThumbHover = MakeThumb(true);

        ScrollTrack = RoundRect(16, 4f, 4f, Gray(0.12f, 0.6f), 0f, Gray(1f, 0f));
        ScrollThumb = RoundRect(16, 4f, 4f, Gray(1f, 0.55f), 0f, Gray(1f, 0f));

        FieldNormal = RoundRect(22, 0.5f, 7f, Gray(0.07f), 1f, Gray(1f, 0.40f));
        FieldFocus = RoundRect(22, 0.5f, 7f, Gray(0.09f), 1.4f, Gray(1f, 1f));

        Chip = RoundRect(22, 0.5f, 10f, Gray(1f, 0.10f), 1f, Gray(1f, 0.55f));

        var line = new Texture2D(1, 1, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave
        };
        line.SetPixels(new[] { new Color(1f, 1f, 1f, 0.55f) });
        line.Apply();
        Line = line;
    }

    private static void ClearStates(GUIStyle s)
    {
        s.normal.background = null;
        s.hover.background = null;
        s.active.background = null;
        s.focused.background = null;
        s.onNormal.background = null;
        s.onHover.background = null;
        s.onActive.background = null;
        s.onFocused.background = null;
    }

    private static void Build()
    {
        if (_skin != null) return;

        BuildTextures();

        _skin = Object.Instantiate(GUI.skin);
        _skin.hideFlags = HideFlags.HideAndDontSave;

        // Labels
        var label = _skin.label;
        label.fontSize = 14;
        label.normal.textColor = TextNormal;

        // Window
        var window = _skin.window;
        ClearStates(window);
        window.normal.background = WindowTex;
        window.onNormal.background = WindowTex;
        window.border = UIHelpers.Offset(25, 25, 25, 25);
        window.padding = UIHelpers.Offset(14, 14, 36, 14);
        window.overflow = UIHelpers.Offset(0, 0, 0, 0);
        window.contentOffset = new Vector2(0f, -22f);
        window.alignment = TextAnchor.UpperCenter;
        window.fontSize = 14;
        window.fontStyle = FontStyle.Bold;
        window.normal.textColor = TextNormal;
        window.onNormal.textColor = TextNormal;

        // Box / panel
        var box = _skin.box;
        ClearStates(box);
        box.normal.background = PanelTex;
        box.border = UIHelpers.Offset(10, 10, 10, 10);
        box.padding = UIHelpers.Offset(10, 10, 8, 8);
        box.normal.textColor = TextNormal;

        // Buttons
        var button = _skin.button;
        ClearStates(button);
        button.normal.background = BtnNormal;
        button.hover.background = BtnHover;
        button.active.background = BtnActive;
        button.onNormal.background = BtnNormal;
        button.onHover.background = BtnHover;
        button.onActive.background = BtnActive;
        button.border = UIHelpers.Offset(9, 9, 9, 9);
        button.padding = UIHelpers.Offset(12, 12, 5, 5);
        button.fontSize = 14;
        button.alignment = TextAnchor.MiddleCenter;
        button.normal.textColor = TextNormal;
        button.hover.textColor = Color.white;
        button.active.textColor = Color.white;
        button.onNormal.textColor = TextNormal;
        button.onHover.textColor = Color.white;
        button.onActive.textColor = Color.white;

        // Toggles (switch style)
        var toggle = _skin.toggle;
        ClearStates(toggle);
        toggle.normal.background = SwitchOff;
        toggle.hover.background = SwitchOffHover;
        toggle.active.background = SwitchOffHover;
        toggle.focused.background = SwitchOff;
        toggle.onNormal.background = SwitchOn;
        toggle.onHover.background = SwitchOnHover;
        toggle.onActive.background = SwitchOnHover;
        toggle.onFocused.background = SwitchOn;
        toggle.border = UIHelpers.Offset(47, 2, 11, 12);
        toggle.padding = UIHelpers.Offset(56, 0, 0, 0);
        toggle.overflow = UIHelpers.Offset(0, 0, 0, 0);
        toggle.margin = UIHelpers.Offset(4, 4, 3, 3);
        toggle.fixedHeight = 24f;
        toggle.alignment = TextAnchor.MiddleLeft;
        toggle.fontSize = 14;
        toggle.normal.textColor = TextNormal;
        toggle.hover.textColor = Color.white;
        toggle.active.textColor = Color.white;
        toggle.focused.textColor = TextNormal;
        toggle.onNormal.textColor = Color.white;
        toggle.onHover.textColor = Color.white;
        toggle.onActive.textColor = Color.white;
        toggle.onFocused.textColor = Color.white;

        // Horizontal slider
        var slider = _skin.horizontalSlider;
        ClearStates(slider);
        slider.normal.background = SliderTrack;
        slider.hover.background = SliderTrack;
        slider.active.background = SliderTrack;
        slider.border = UIHelpers.Offset(5, 5, 5, 5);
        slider.fixedHeight = 8f;
        slider.margin = UIHelpers.Offset(4, 4, 8, 8);
        slider.padding = UIHelpers.Offset(0, 0, 0, 0);

        var thumb = _skin.horizontalSliderThumb;
        ClearStates(thumb);
        thumb.normal.background = SliderThumb;
        thumb.hover.background = SliderThumbHover;
        thumb.active.background = SliderThumbHover;
        thumb.border = UIHelpers.Offset(0, 0, 0, 0);
        thumb.fixedWidth = 20f;
        thumb.fixedHeight = 0f;
        thumb.overflow = UIHelpers.Offset(0, 0, 6, 6);
        thumb.padding = UIHelpers.Offset(0, 0, 0, 0);

        // Vertical scrollbar
        var vbar = _skin.verticalScrollbar;
        ClearStates(vbar);
        vbar.normal.background = ScrollTrack;
        vbar.border = UIHelpers.Offset(6, 6, 6, 6);
        vbar.fixedWidth = 8f;
        vbar.margin = UIHelpers.Offset(2, 0, 0, 0);

        var vthumb = _skin.verticalScrollbarThumb;
        ClearStates(vthumb);
        vthumb.normal.background = ScrollThumb;
        vthumb.hover.background = ScrollThumb;
        vthumb.active.background = ScrollThumb;
        vthumb.border = UIHelpers.Offset(6, 6, 6, 6);
        vthumb.fixedWidth = 8f;
        vthumb.overflow = UIHelpers.Offset(0, 0, 0, 0);
        vthumb.padding = UIHelpers.Offset(0, 0, 0, 0);

        // Text fields
        foreach (var field in new[] { _skin.textField, _skin.textArea })
        {
            ClearStates(field);
            field.normal.background = FieldNormal;
            field.hover.background = FieldNormal;
            field.focused.background = FieldFocus;
            field.active.background = FieldFocus;
            field.border = UIHelpers.Offset(9, 9, 9, 9);
            field.padding = UIHelpers.Offset(8, 8, 5, 5);
            field.fontSize = 14;
            field.normal.textColor = TextNormal;
            field.hover.textColor = TextNormal;
            field.focused.textColor = Color.white;
            field.active.textColor = Color.white;
        }

        _skin.settings.cursorColor = Color.white;
        _skin.settings.selectionColor = new Color(0f, 0.8f, 1f, 0.35f);
    }

    // ───────────────────────── Accent / apply ─────────────────────────

    private static Color ResolveAccent()
    {
        if (CheatToggles.rgbMode)
            return Color.HSVToRGB(MenuUI.hue, 0.85f, 1f);

        var raw = MalumMenu.menuHtmlColor?.Value;
        if (string.IsNullOrWhiteSpace(raw)) return DefaultAccent;

        if (ColorUtility.TryParseHtmlString(raw, out var parsed)) return parsed;
        if (!raw.StartsWith("#") && ColorUtility.TryParseHtmlString("#" + raw, out parsed)) return parsed;

        return DefaultAccent;
    }

    // Must be called at the start of every OnGUI that draws a window
    public static void Apply()
    {
        Build();

        Accent = ResolveAccent();
        AccentLight = Color.Lerp(Accent, Color.white, 0.55f);

        // Dynamic text colors that follow the accent
        _skin.window.normal.textColor = AccentLight;
        _skin.window.onNormal.textColor = AccentLight;
        _skin.toggle.onNormal.textColor = AccentLight;
        _skin.toggle.onHover.textColor = AccentLight;
        _skin.toggle.onActive.textColor = AccentLight;
        _skin.toggle.onFocused.textColor = AccentLight;
        _skin.settings.cursorColor = AccentLight;

        GUI.skin = _skin;
        GUI.backgroundColor = Accent; // Tints every neutral texture with the accent color
        GUI.contentColor = Color.white;
    }
}
