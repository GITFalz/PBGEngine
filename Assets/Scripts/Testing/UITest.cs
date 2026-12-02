using PBG;
using PBG.Core;
using PBG.Data;
using PBG.Font;
using PBG.Graphics;
using PBG.MathLibrary;
using PBG.NewUI;
using PBG.Serialization;
using static PBG.NewUI.Styles;

[Restricted]
public class UITest : ScriptingNode
{
    [Expose]
    public UIController Controller;
    private UIText _fps;

    // Surfaces (darkest to lightest)
    public static readonly Color Window        = new("#1B1B1B"); // app background, tab strip
    public static readonly Color Field         = new("#1D1D1D"); // recessed fields, toggle track
    public static readonly Color Panel         = new("#282828"); // panels, toolbars
    public static readonly Color PanelAlt      = new("#2F2F2F"); // component sections, buttons
    public static readonly Color Raised        = new("#383838"); // hover, scrollbar thumb

    // Borders and highlights
    public static readonly Color Border        = new("#111111"); // 1px outline on everything
    public static readonly Color Line          = new("#3D3D3D"); // subtle dividers
    public static readonly Color TopHighlight  = new("#FFFFFF0D"); // inner top-edge sheen (RRGGBBAA)
    public static readonly Color SectionHeader = new("#FFFFFF08"); // component header tint (RRGGBBAA)

    // Text
    public static readonly Color Text          = new("#D2D2D2");
    public static readonly Color TextDim       = new("#8A8A8A");
    public static readonly Color TextOnAccent  = new("#FFFFFF");

    // Accent / selection
    public static readonly Color Accent        = new("#2C5D87"); // selected row, active button, toggle on
    public static readonly Color AccentBorder  = new("#17364F");
    public static readonly Color Focus         = new("#4A90D9"); // focused input border
    public static readonly Color Outline       = new("#FF9A2E"); // selected object outline in viewport

    // Play mode
    public static readonly Color Play          = new("#3B7A3B");
    public static readonly Color PlayBorder    = new("#1C3D1C");

    // Axis colors
    public static readonly Color AxisX         = new("#D9534F");
    public static readonly Color AxisY         = new("#7BC043");
    public static readonly Color AxisZ         = new("#4A90D9");

    // Hierarchy icons
    public static readonly Color IconCube      = new("#6AA7D8");
    public static readonly Color IconCamera    = new("#C9A24B");
    public static readonly Color IconLight     = new("#E8D26A");
    public static readonly Color IconDefault   = new("#8A8A8A");

    // Viewport
    public static readonly Color SkyTop        = new("#4B5D73");
    public static readonly Color SkyHorizon    = new("#6F7F90");
    public static readonly Color GroundNear    = new("#3A3D40");
    public static readonly Color GroundFar     = new("#2C2E30");
    public static readonly Color GridLine      = new("#FFFFFF14"); // (RRGGBBAA)
    public static readonly Color ViewportChip  = new("#222222CC"); // overlay buttons (RRGGBBAA)
    public static readonly Color StatsChip     = new("#00000088"); // FPS label (RRGGBBAA)

    // Demo mesh shading (top / front / side faces)
    public static readonly Color PlayerTop     = new("#8FC0EA");
    public static readonly Color PlayerFront   = new("#6AA7D8");
    public static readonly Color PlayerSide    = new("#4E8BBF");
    public static readonly Color GroundTop     = new("#7A8A5A");
    public static readonly Color GroundFront   = new("#667448");
    public static readonly Color GroundSide    = new("#535F3A");
    public static readonly Color WeaponTop     = new("#E8C36A");
    public static readonly Color WeaponFront   = new("#C9A24B");
    public static readonly Color WeaponSide    = new("#A98733");

    void Start()
    {
        Controller = Transform.GetComponent<UIController>();
        
        /*
        Controller += new UICol(w_full, h_full)[
            new UIText("FPS: 9999").Out(out _fps),
            new UICol(w_[100], h_[100], mask_children, middle_center, blank_full_g_[30], hover_scale_[2f], hover_scale_duration_[2f], hover_scale_easeinout)[
                new UICol(w_[80], h_[80], blank_full_g_[40], hover_rotation_[25f], hover_rotation_duration_[2f], hover_rotation_easeinout)[
                    new UICol(w_[60], h_[60], blank_full_g_[50], hover_rotation_[25f], hover_rotation_duration_[2f], hover_rotation_easeinout)
                ]
            ]
        ];
        */ 

        var background = new UICol().Wpc(100).Hpc(100).Color(Window)[
            /*new UIHCol().Wpc(100, -10).Wpx(100).Hpx(40).Top(5).MiddleCenter().Gap(10).Color(Panel).Corner(10)[
                new UIText("PBG EDITOR")
                //new UIImg().Wpx(50).Hpx(30).Left(5).Middle().Corner(5).Color(Raised)
            ]*/
            new UICol().MiddleCenter().FitChildren().Padding(5).Color(Panel).Corner(10).Out(out var textCollection)
        ];

        PString mainPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

        string openSansPath = mainPath / "OpenSans" / "OpenSans-Bold.ttf";

        var parser = new FontParser(openSansPath);
        parser.Parse();

        Vector2 previous = Vector2.Zero;

        for (int i = 0; i < parser.XCoords.Length; i++)
        {
            float x = parser.XCoords[i];
            float y = parser.YCoords[i];

            float scale = 0.1f;

            Vector2 current = previous + new Vector2(x * scale, y * scale);

            var element = new UIImg().Wpx(5).Hpx(5).Color(Accent).Left(current.X).Top(current.Y);
            textCollection.Add(element);

            previous = current;
        }

        Controller.Add(background);
    }

    void Update()
    {
        if (GameTime.FpsUpdated)
        {
            //_fps.UpdateText("FPS: " + GameTime.Fps);
        }
    }
    
    [Expose]
    public void RecompileUIShader()
    {
        GFX.DeviceWaitIdle();
        UIShader.Shader?.RenewDescriptors();
    }
}