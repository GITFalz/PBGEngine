using PBG.Data;
using PBG.Files;
using PBG.NewUI;

public partial class TestUI : UIBuilder
{
    public UICol Main = null!;
    public UICol LeftPanel = null!;
    public UICol CenterPanel = null!;

    public UIText FPSText = null!;

    public UICol AssetManagerPanel = null!;
    public UICol AssetManager = null!;
    public UICol FileManagerPanel = null!;

    public UICol RightPanel = null!;

    public UICol ViewportPanel = null!;

    private ScaleTracker scaleTracker = new();

    public float HeaderHeight = 35f;

    public override UIElement GetUI() =>
    new UICol().Wpc(100).Hpc(100).Padding(5).Color(Window).Out(out Main)[
        new UIVCol().MiddleCenter().Wpc(100).Hpc(100).Gap(5)[
            new UICol().Hpx(40).Wpc(100)[
                new UIText("PBG Engine").Font("OpenSans-Bold").MiddleLeft().Left(10).FontSize(0.3f).Color(Text),
                new UIText("   0 FPS").MiddleRight().Right(10).Color(Text).FontSize(0.25f).Out(out FPSText)
            ],
            new UIHCol().Wpc(100).Hpc(100)[
                new UICol().Hpc(100).Wpx(240).Color(Viewport).Corner(10).Out(out LeftPanel)[
                    new UICol().Hpx(HeaderHeight).Padding(10).Wpc(100).Color(Panel).Border(0, 1, 0, 0).BorderColor(TopHighlight).Corner(10, 10, 0, 0)[
                        new UIText("Hierarchy").MiddleLeft().FontSize(0.22f).Color(TextDimmer)
                    ]
                ],
                new UIImg().Hpc(100).Wpx(5)
                    .OnClick(i => scaleTracker.TrackWidth(i.Parent, LeftPanel))
                    .OnHold(i => scaleTracker.Move(Input.MouseDelta.X, 40, Main.Width - RightPanel.Width - 60)),
                new UIVCol().Hpc(100).Wpc(100)[
                    new UIVCol().Wpc(100).Hpc(100).Color(Viewport).Corner(10).Out(out CenterPanel)[
                        new UIHCol().Hpx(HeaderHeight).Padding(10).Wpc(100).Color(Panel).Corner(10, 10, 0, 0).Border(0, 1, 0, 0).BorderColor(TopHighlight)[
                            new UICol().GrowFromChildren().MiddleLeft().Padding(10).BorderBottom(2).BorderColor(Focus).OnClick(ViewportSwitch)[
                                new UIText("Viewport").MiddleCenter().FontSize(0.22f).Color(TextDimmer)
                            ],
                            new UICol().GrowFromChildren().MiddleLeft().Padding(10).BorderColor(Focus).OnClick(ViewportSwitch)[
                                new UIText("Shader").MiddleCenter().FontSize(0.22f).Color(TextDimmer)
                            ]
                        ],
                        new UICol().Wpc(100).Hpc(100).Out(out ViewportPanel),
                        new UICol().Color(Panel).Corner(0, 0, 10, 10).Wpc(100).Hpx(10)
                    ],
                    new UIImg().Wpc(100).Hpx(5)
                        .OnClick(i => scaleTracker.TrackHeight(i.Parent, AssetManagerPanel))
                        .OnHold(i => scaleTracker.Move(-Input.MouseDelta.Y, 40, i.Parent!.Height - 45)),
                    new UIVCol().MaskChildren().Wpc(100).Hpx(240).Color(Panel).Border(0, 1, 0, 0).BorderColor(TopHighlight).Corner(10).Out(out AssetManagerPanel)[
                        new UICol().Hpx(HeaderHeight).Padding(10).Wpc(100)[
                            new UIText("Assets").MiddleLeft().FontSize(0.22f).Color(TextDimmer) 
                        ],
                        new UIHCol().Wpc(100).Hpc(100).Out(out AssetManager)[
                            new UIVCol().MaskChildren().Corner(0, 0, 0, 10).Color(AxisY).Wpx(150).Hpc(100)[
                                new Foreach<string>(Directory.GetDirectories(FileManager.AssetsPath), (path, i) => 
                                {
                                    return new UICol().Wpc(100).Hpx(30).PaddingLeft(7).Color(Path.GetFileName(path) == "shaders" ? Panel : Field).OnClick(col =>
                                    {
                                        AssetSwitch(col, path);
                                    })[
                                        new UIText(Path.GetFileName(path) ?? "N/A").MiddleLeft().FontSize(0.2f).Color(TextDimmer)
                                    ];
                                })
                            ],
                            new UIVCol().MaskChildren().Corner(0, 0, 10, 0).AllowScrolling().GridChildren().Color(Viewport).Wpc(100).Hpc(100).Padding(10).Gap(10).Out(out FileManagerPanel)[
                                new Foreach<string>(Directory.GetDirectories(FileManager.ShaderPath), (path, i) =>
                                {
                                    return new UICol().Wpx(120).Hpx(120).Color(Panel).Corner(5)[
                                        new UIText(Path.GetFileName(path) ?? "N/A").BottomCenter().Bottom(5).FontSize(0.18f).Color(TextDimmer)
                                    ];
                                })
                            ]
                        ],
                        new Run(() =>
                        {
                            var directories = Directory.GetDirectories(FileManager.AssetsPath);
                        })
                    ]
                ],
                new UIImg().Hpc(100).Wpx(5)
                    .OnClick(i => scaleTracker.TrackWidth(i.Parent, RightPanel))
                    .OnHold(i => scaleTracker.Move(-Input.MouseDelta.X, 40, Main.Width - LeftPanel.Width - 60)),
                new UIVCol().Hpc(100).Wpx(240).Color(Viewport).Corner(10).Out(out RightPanel)[
                    new UICol().Hpx(HeaderHeight).Padding(10).Wpc(100).Color(Panel).Border(0, 1, 0, 0).BorderColor(TopHighlight).Corner(10, 10, 0, 0)[
                        new UIText("Inspector").MiddleLeft().FontSize(0.22f).Color(TextDimmer) 
                    ],
                    new UIVCol().MaskChildren().AllowScrolling().Wpc(100).Hpc(100).Padding(10).Gap(10)
                ]
            ]
        ]
    ];

    public void ViewportSwitch(UIElement element)
    {
        var parent = element.Parent;
        if (parent is null)
            return;

        for (int i = 0; i < parent.Children.Count; i++)
        {
            var child = parent.Children[i];
            child.BorderBottom(0);
        }

        element.BorderBottom(2);
        parent.Update();
    }

    public void AssetSwitch(UIElement element, string path)
    {
        var parent = element.Parent;
        if (parent is null)
            return;

        for (int i = 0; i < parent.Children.Count; i++)
        {
            var child = parent.Children[i];
            child.Color(Field);
        }

        element.Color(Panel);
        parent.Update();
    }

    public UIElement InspectorElement(string name) =>
    new UIVCol().Wpc(100).GrowFromChildren().Color(Field).Border(0, 1, 0, 0).BorderColor(TopHighlight).Corner(10).OnClick(ToggleComponent)[
        new UICol().Hpx(30).Padding(10).Wpc(100).BorderBottom(1).BorderColor(Border)[
            new UIText(name).MiddleLeft().FontSize(0.22f).Color(TextDimmer) 
        ],
        new UIVCol().GrowFromChildren().Wpc(100)[
            new UIText("Position").MiddleLeft().FontSize(0.22f).Color(TextDimmer),
            new UIText("B").MiddleLeft().FontSize(0.22f).Color(TextDimmer),
            new UIText("C").MiddleLeft().FontSize(0.22f).Color(TextDimmer)
        ]
    ];

    public void ToggleComponent(UIVCol col)
    {
        var child = col.QueryElement<UIVCol>();
        var header = col.QueryElement<UICol>();
        if (child is null || header is null)
            return;
        
        header.BorderBottom(child.Visible ? 0 : 1u);
        child.Visible = !child.Visible;
        RightPanel.Update();
    }
}   