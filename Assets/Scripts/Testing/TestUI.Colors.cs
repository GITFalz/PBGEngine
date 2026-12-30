using PBG.MathLibrary;

public partial class TestUI
{
    // Surfaces (darkest to lightest)
    public static readonly Color Window        = new("#141414"); // app background, tab strip
    public static readonly Color Field         = new("#1D1D1D"); // recessed fields, toggle track
    public static readonly Color Viewport      = new("#212121"); // recessed fields, toggle track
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
    public static readonly Color TextDimmer    = new("#585858");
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
}