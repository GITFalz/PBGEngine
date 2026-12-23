using PBG;
using PBG.Core;
using PBG.Data;
using PBG.Debug;
using PBG.Files;
using PBG.Font;
using PBG.Graphics;
using PBG.MathLibrary;
using PBG.NewUI;
using PBG.Serialization;
using Silk.NET.Vulkan;
using static PBG.NewUI.Styles;

[Restricted]
[InternalSystemInit(InitPriority.Shader)]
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

    public LineDraw LineDraw = new();
    public PointDraw PointDraw = new();


    public static Shader Shader;
    public static Descriptor Descriptor;
    public static int Model;
    public static int Projection;
    public static int Size;
    public static int Uv;


    public Vector4 Uvs = Vector4.Zero;


    public static void Init()
    {
        ShaderInfo info = new()
        {
            VertexShaderFile = "msdf".P() / "msdf_test.vert",
            FragmentShaderFile = "msdf".P() / "msdf_test.frag"
        };

        info.ColorBlendAttachment.ColorWriteMask = ColorComponentFlags.RBit | ColorComponentFlags.GBit | ColorComponentFlags.BBit | ColorComponentFlags.ABit;
        info.ColorBlendAttachment.BlendEnable = true;
        info.ColorBlendAttachment.SrcColorBlendFactor = BlendFactor.SrcAlpha;
        info.ColorBlendAttachment.DstColorBlendFactor = BlendFactor.OneMinusSrcAlpha;
        info.ColorBlendAttachment.ColorBlendOp = BlendOp.Add;
        info.ColorBlendAttachment.SrcAlphaBlendFactor = BlendFactor.One;
        info.ColorBlendAttachment.DstAlphaBlendFactor = BlendFactor.OneMinusSrcAlpha;
        info.ColorBlendAttachment.AlphaBlendOp = BlendOp.Add;

        info.Rasterizer.CullMode = CullModeFlags.BackBit;

        Shader = new(info);

        Shader.Compile();

        Model = Shader.GetLocation("ubo.model");
        Projection = Shader.GetLocation("ubo.projection");
        Size = Shader.GetLocation("ubo.size");
        Uv = Shader.GetLocation("ubo.uv");

        Descriptor = Shader.GetDescriptorSet();


    }


    [Expose]
    public void RecompileShader()
    {
        GFX.DeviceWaitIdle();
        Shader.RenewDescriptors();
    }

    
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
            new UICol().Top(5).MiddleCenter().Padding(5).FitChildren().Gap(10).Color(Panel).Corner(10)[
                new UIText("PBG EDITOR")
                //new UIImg().Wpx(50).Hpx(30).Left(5).Middle().Corner(5).Color(Raised)
            ]/*,
            new UICol().MiddleCenter().FitChildren().Padding(5).Color(Panel).Corner(10).Out(out var textCollection).SetOnHold(col =>
            {
                if (!Input.MouseMoved)
                    return;

                col.OffsetX += Input.MouseDelta.X;
                col.OffsetY += Input.MouseDelta.Y;

                col.UpdatePosition();
                col.AbortInteractions();
            })*/
        ];

        if (UIController.DefaultFont.CMap.TryGetValue('A', out var index))
        {
            var glyphData = UIController.DefaultFont.GlyphDatas[index];
            Uvs = new(glyphData.UvMinX, glyphData.UvMaxX, glyphData.UvMinY, glyphData.UvMaxY);
        }

        //LineDraw.Generate();
        //PointDraw.Generate();

        //Controller.Add(background);

        Descriptor.BindTexture(UIController.GlyphTexture, 1);
    }

    void Update()
    {
        if (GameTime.FpsUpdated)
        {
            //_fps.UpdateText("FPS: " + GameTime.Fps);
        }

        if (Input.IsMouseDown(MouseButton.Left))
        {
            LineDraw.Position += Input.MouseDelta;
            PointDraw.Position += Input.MouseDelta;
        }

        if (Input.ScrollDelta.Y != 0)
        {
            float scale = Mathf.Clampy(LineDraw.Scale + Input.ScrollDelta.Y * LineDraw.Scale * 0.1f, 0.2f, 10f);
            LineDraw.Scale = scale;
            PointDraw.Scale = scale;
        }
    }

    void Render()
    {
        Matrix4 model = Matrix4.Identity;
        Matrix4 projection = Matrix4.CreateOrthographicOffCenter(0, GameWindow.Width, 0, GameWindow.Height, -2, 2);

        Shader.Bind();
        Descriptor.Bind();

        Descriptor.UniformMatrix4(Model, model);
        Descriptor.UniformMatrix4(Projection, projection);
        Descriptor.Uniform2(Size, new Vector2(330, 550));
        Descriptor.Uniform4(Uv, Uvs);

        GFX.Draw(6, 1, 0, 0);
    }
    
    [Expose]
    public void RecompileUIShader()
    {
        GFX.DeviceWaitIdle();
        UIShader.Shader?.RenewDescriptors();
    }
}