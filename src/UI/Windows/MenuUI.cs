using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

namespace MalumMenu;

public class MenuUI : MonoBehaviour
{
    public static int windowHeight = 590;
    public static int windowWidth = 840;
    private const float SidebarWidth = 172f;
    public static Rect windowRect;

    public static bool isGUIActive = false;
    private List<ITab> _tabs = new();
    private int _selectedTab;
    private Vector2[] _tabScroll;
    private static GUIStyle _windowStyle;
    public static float hue; // For RGB mode
    private static bool _lastUIHidden;

    private void Start()
    {
        // Add all tabs on start
        _tabs.Add(new MovementTab());
        _tabs.Add(new ESPTab());
        _tabs.Add(new RolesTab());
        _tabs.Add(new ShipTab());
        _tabs.Add(new ChatTab());
        _tabs.Add(new AnimationsTab());
        _tabs.Add(new ConsoleTab());
        _tabs.Add(new HostOnlyTab());
        _tabs.Add(new PassiveTab());
        _tabs.Add(new ModesTab());
        _tabs.Add(new ConfigTab());
        // _tabs.Add(new OverloadTab());

        _tabScroll = new Vector2[_tabs.Count];

        // Instantiate 2D area of MenuUI
        windowRect = new(
            Screen.width / 2f - windowWidth / 2f,
            Screen.height / 2f - windowHeight / 2f,
            windowWidth,
            windowHeight
        );
    }

    // Window style without the title bar area (the header is drawn manually)
    private static GUIStyle WindowStyle
    {
        get
        {
            if (_windowStyle == null)
            {
                _windowStyle = new GUIStyle(GUI.skin.window)
                {
                    padding = UIHelpers.Offset(14, 14, 14, 14),
                    contentOffset = Vector2.zero
                };
            }

            return _windowStyle;
        }
    }

    private void Update()
    {

        // Hide / show everything with the hide keybind (default: END)
        try
        {
            var hideKey = Utils.StringToKeycode(MalumMenu.hideUIKeybind.Value);

            if (Input.GetKeyDown(hideKey) && hideKey != Utils.StringToKeycode(MalumMenu.menuKeybind.Value))
            {
                MalumMenu.isUIHidden = !MalumMenu.isUIHidden;
            }
        }
        catch (System.Exception e)
        {
            MalumMenu.Log.LogError("HideUI keybind error: " + e.Message);
        }

        if (Input.GetKeyDown(Utils.StringToKeycode(MalumMenu.menuKeybind.Value)))
        {
            // Enable or disable GUI with DELETE key
            // If the UI was hidden, this key brings it back and opens the menu
            if (MalumMenu.isUIHidden)
            {
                MalumMenu.isUIHidden = false;
                isGUIActive = true;
            }
            else
            {
                isGUIActive = !isGUIActive;
            }

            if (MalumMenu.menuOpenOnMouse.Value)
            {
                // Teleport the window to the mouse for immediate use
                Vector2 mousePosition = Input.mousePosition;
                windowRect.position = new Vector2(mousePosition.x, Screen.height - mousePosition.y);
            }
        }

        if (CheatToggles.rgbMode)
        {
            hue += Time.deltaTime * 0.3f; // Adjust speed of color change, higher multiplier = faster
            if (hue > 1f) hue -= 1f; // Loop hue back to 0 when it exceeds 1
        }

        if (CheatToggles.stealthMode != MalumMenu.inStealthMode)
        {
            MalumMenu.inStealthMode = CheatToggles.stealthMode;

            Scene scene = SceneManager.GetActiveScene();

            if (scene.name == "MainMenu" || scene.name == "MatchMaking")
            {
                SceneManager.LoadScene(scene.name);
            }
        }

        // Reload the main menu scene when the hidden state changes so the version text is rebuilt
        if (_lastUIHidden != MalumMenu.isUIHidden)
        {
            _lastUIHidden = MalumMenu.isUIHidden;

            Scene hideScene = SceneManager.GetActiveScene();

            if (hideScene.name == "MainMenu" || hideScene.name == "MatchMaking")
            {
                SceneManager.LoadScene(hideScene.name);
            }
        }

        if (CheatToggles.panicMode) Utils.Panic();

        var stamp = ModManager.Instance.ModStamp;
        if (stamp) stamp.enabled = !(MalumMenu.inStealthMode || MalumMenu.isPanicked || MalumMenu.isUIHidden);

        if (CheatToggles.openConfig)
        {
            Utils.OpenConfigFile();
            CheatToggles.openConfig = false;
        }

        if (CheatToggles.reloadConfig)
        {
            MalumMenu.Plugin.Config.Reload();
            CheatToggles.reloadConfig = false;
        }

        if (CheatToggles.saveProfile)
        {
            CheatToggles.saveProfile = false; // Disable first to avoid saving it to profile
            CheatToggles.SaveTogglesToProfile();
        }

        if (CheatToggles.loadProfile)
        {
            CheatToggles.LoadTogglesFromProfile();
            CheatToggles.loadProfile = false;
        }

        // Some cheats only work if the LocalPlayer exists, so they are turned off if it does not
        if(!Utils.isPlayer)
        {
            CheatToggles.setFakeRole = false;
            CheatToggles.setFakeAlive = false;
            CheatToggles.killAll = false;
            CheatToggles.telekillPlayer = false;
            CheatToggles.killAllCrew = false;
            CheatToggles.killAllImps = false;
            CheatToggles.teleportPlayer = false;
            CheatToggles.spectate = false;
            CheatToggles.freecam = false;
            CheatToggles.killPlayer = false;
            CheatToggles.callMeeting = false;

            if (CheatToggles.runOverload)
            {
                OverloadUI.StopOverload();
            }
        }

        // Some cheats only work if the ship exists, so they are turned off if it does not
        if(!Utils.isShip)
        {
            CheatToggles.sabotageMap = false;
            CheatToggles.unfixableLights = false;
            CheatToggles.completeMyTasks = false;
            CheatToggles.kickVents = false;
            CheatToggles.reportBody = false;
            CheatToggles.closeMeeting = false;
            CheatToggles.reactorSab = false;
            CheatToggles.oxygenSab = false;
            CheatToggles.commsSab = false;
            CheatToggles.elecSab = false;
            CheatToggles.mushSab = false;
            CheatToggles.closeAllDoors = false;
            CheatToggles.openAllDoors = false;
            CheatToggles.spamCloseAllDoors = false;
            CheatToggles.spamOpenAllDoors = false;
            CheatToggles.mushSpore = false;

            MalumCheats.StopShipAnimCheats();
        }

        if(!Utils.isHost && !Utils.isFreePlay)
        {
            CheatToggles.killAll = false;
            CheatToggles.telekillPlayer = false;
            CheatToggles.killAllCrew = false;
            CheatToggles.killAllImps = false;
            CheatToggles.killPlayer = false;
            CheatToggles.ejectPlayer = false;
            CheatToggles.noKillCd = false;
            CheatToggles.killAnyone = false;
            CheatToggles.killVanished = false;
            CheatToggles.forceStartGame = false;
            CheatToggles.skipMeeting = false;
            CheatToggles.voteImmune = false;
            CheatToggles.noGameEnd = false;
            CheatToggles.showProtectMenu = false;
            CheatToggles.showRolesMenu = false;
            CheatToggles.noOptionsLimits = false;
        }

        // Some cheats only work if in a meeting, so they are turned off if it does not
        if (!Utils.isMeeting)
        {
            CheatToggles.skipMeeting = false;
            CheatToggles.ejectPlayer = false;
        }
    }

    public void OnGUI()
    {
        if (!isGUIActive || MalumMenu.isPanicked || MalumMenu.isUIHidden) return;

        UIHelpers.ApplyUIColor();

        windowRect = GUI.Window((int)WindowId.MenuUI, windowRect, (GUI.WindowFunction)WindowFunction, "", WindowStyle);
    }

    private void DrawHeader()
    {
        GUILayout.BeginHorizontal(GUILayout.Height(36));

        GUILayout.Label("MalumMenu", GUIStylePreset.BrandTitle, GUILayout.ExpandWidth(false));
        GUILayout.Space(6);
        GUILayout.Label("Powered by " + MalumMenu.poweredBy, GUIStylePreset.PoweredBy, GUILayout.ExpandWidth(false));

        GUILayout.FlexibleSpace();

        GUILayout.Label(MalumMenu.creditName + "  •  v" + MalumMenu.malumVersion, GUIStylePreset.Chip, GUILayout.ExpandWidth(false), GUILayout.Height(22));

        GUILayout.EndHorizontal();

        GUILayout.Box("", GUIStylePreset.Separator, GUILayout.Height(1f), GUILayout.ExpandWidth(true));
        GUILayout.Space(4);
    }

    private void DrawSidebar()
    {
        GUILayout.BeginVertical(GUI.skin.box, GUILayout.Width(SidebarWidth), GUILayout.ExpandHeight(true));

        for (var i = 0; i < _tabs.Count; i++)
        {
            var selected = _selectedTab == i;

            // The tab icons are white: tint them with the accent when selected
            GUI.contentColor = selected ? NeonTheme.AccentLight : new Color(0.75f, 0.78f, 0.82f);

            var style = selected ? GUIStylePreset.TabButtonActive : GUIStylePreset.TabButton;

            if (GUILayout.Button(new GUIContent($"  {_tabs[i].name}", _tabs[i].icon, null), style, GUILayout.Height(34)))
                _selectedTab = i;

            GUI.contentColor = Color.white;
        }

        GUILayout.FlexibleSpace();

        GUILayout.Label($"[{MalumMenu.menuKeybind.Value}]  menu", GUIStylePreset.Hint);
        GUILayout.Label($"[{MalumMenu.hideUIKeybind.Value}]  hide", GUIStylePreset.Hint);

        GUILayout.EndVertical();
    }

    private void DrawContent()
    {
        GUILayout.BeginVertical(GUI.skin.box, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

        if (_tabScroll != null && _selectedTab >= 0 && _selectedTab < _tabs.Count)
        {
            GUILayout.Label(_tabs[_selectedTab].name, GUIStylePreset.TabTitle);

            GUILayout.Box("", GUIStylePreset.Separator, GUILayout.Height(1f), GUILayout.ExpandWidth(true));
            GUILayout.Space(4);

            _tabScroll[_selectedTab] = GUILayout.BeginScrollView(_tabScroll[_selectedTab], GUIStyle.none, GUI.skin.verticalScrollbar);
            _tabs[_selectedTab].Draw();
            GUILayout.EndScrollView();
        }

        GUILayout.EndVertical();
    }

    public void WindowFunction(int windowID)
    {
        DrawHeader();

        GUILayout.BeginHorizontal();

        DrawSidebar();

        GUILayout.Space(8f);

        DrawContent();

        GUILayout.EndHorizontal();

        // Only the header area drags the window, so sliders and scroll views never move it
        GUI.DragWindow(new Rect(0f, 0f, windowWidth, 56f));
    }
}
