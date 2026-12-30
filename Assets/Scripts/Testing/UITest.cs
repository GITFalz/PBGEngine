using PBG;
using PBG.Core;
using PBG.Data;
using PBG.Debug;
using PBG.Files;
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

    public LineDraw LineDraw = new();
    public PointDraw PointDraw = new();

    public UIBuilderHotReload _hotReload;
    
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

        DirectoryInfo? projectDirectory = new(AppContext.BaseDirectory);
        while (projectDirectory is not null
            && !File.Exists(Path.Combine(projectDirectory.FullName, "PBGEngine.csproj")))
        {
            projectDirectory = projectDirectory.Parent;
        }

        if (projectDirectory is null)
            throw new DirectoryNotFoundException("Could not locate PBGEngine.csproj from the application directory.");

#if DEBUG
        const string buildConfiguration = "Debug";
#else
        const string buildConfiguration = "Release";
#endif

        string projectPath = Path.Combine(projectDirectory.FullName, "PBGEngine.csproj");
        string sourceFilePath = Path.Combine(projectDirectory.FullName, "Assets", "Scripts", "Testing", "TestUI.cs");
        string assemblyPath = typeof(UITest).Assembly.Location;

        _hotReload = new UIBuilderHotReload(
            Controller,
            projectPath,
            assemblyPath,
            sourceFilePath,
            typeof(TestUI).FullName!,
            buildConfiguration);
            
            /*,
            new UICol().MiddleCenter().FitChildren().Padding(5).Color(Panel).Corner(10).Out(out var textCollection).SetOnHold(col =>
            {
                if (!Input.MouseMoved)
                    return;

                col.OffsetX += Input.MouseDelta.X;
                col.OffsetY += Input.MouseDelta.Y;

                col.UpdatePosition();
                col.AbortInteractions();
            })*/

        //LineDraw.Generate();
        //PointDraw.Generate();

        //DescriptorA.BindTexture(UIController.GlyphTexture, 1);
        //DescriptorB.BindTexture(UIController.GlyphTexture, 1);
        //DescriptorC.BindTexture(UIController.GlyphTexture, 1);
    }

    void Update()
    {
        if (GameTime.FpsUpdated)
        {
            _hotReload.Invoke(ui => ui.FPSText?.UpdateText($"{GameTime.Fps:0} FPS"));
        }

        if (Input.IsMouseDown(MouseButton.Left))
        {
            LineDraw.Position += Input.MouseDelta;
            PointDraw.Position += Input.MouseDelta;
        }

        if (Input.ScrollDelta.Y != 0)
        {
            float scale = Mathf.Clamp(LineDraw.Scale + Input.ScrollDelta.Y * LineDraw.Scale * 0.1f, 0.2f, 10f);
            LineDraw.Scale = scale;
            PointDraw.Scale = scale;
        }
    }

    void Render()
    {
        
    }
    
    [Expose]
    public void RecompileUIShader()
    {
        GFX.DeviceWaitIdle();
        UIShader.Shader?.RenewDescriptors();
    }
}