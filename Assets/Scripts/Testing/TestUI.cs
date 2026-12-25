using PBG.Data;
using PBG.NewUI;

using static UITest;

public partial class TestUI : UIBuilder
{
    public UICol Main;
    public UICol LeftPanel;
    public UICol CenterPanel;
    public UICol AssetManager;
    public UICol RightPanel;

    private ScaleTracker scaleTracker = new();

    public override UIElement GetUI() =>
    new UICol().Wpc(100).Hpc(100).Padding(5).Color(Window).Out(out Main)[
        new UIVCol().MiddleCenter().Wpc(100).Hpc(100).Gap(5)[
            new UICol().Hpx(40).Wpc(100)[
                new UIText("PBG Engine").MiddleLeft().Left(10).FontSize(0.3f).Color(Text)
            ],
            new UIHCol().Wpc(100).Hpc(100)[
                new UICol().Hpc(100).Wpx(240).Color(Panel).Border(0, 1, 0, 0).BorderColor(TopHighlight).Corner(10).Out(out LeftPanel),
                new UIImg().Hpc(100).Wpx(5)
                    .SetOnClick(i => scaleTracker.TrackWidth(i.Parent, LeftPanel))
                    .SetOnHold(i => scaleTracker.Move(Input.MouseDelta.X, 40, Main.Width - RightPanel.Width - 60)),
                new UIVCol().Hpc(100).Wpc(100)[
                    new UICol().Wpc(100).Hpc(100).Color(Panel).Border(0, 1, 0, 0).BorderColor(TopHighlight).Corner(10).Out(out CenterPanel),
                    new UIImg().Wpc(100).Hpx(5)
                        .SetOnClick(i => scaleTracker.TrackHeight(i.Parent, AssetManager))
                        .SetOnHold(i => scaleTracker.Move(-Input.MouseDelta.Y, 40, i.Parent!.Height - 45)),
                    new UICol().Wpc(100).Hpx(240).Color(Panel).Border(0, 1, 0, 0).BorderColor(TopHighlight).Corner(10).Out(out AssetManager)
                ],
                new UIImg().Hpc(100).Wpx(5)
                    .SetOnClick(i => scaleTracker.TrackWidth(i.Parent, RightPanel))
                    .SetOnHold(i => scaleTracker.Move(-Input.MouseDelta.X, 40, Main.Width - LeftPanel.Width - 60)),
                new UICol().Hpc(100).Wpx(240).Color(Panel).Border(0, 1, 0, 0).BorderColor(TopHighlight).Corner(10).Out(out RightPanel)
            ]
        ]
    ];
}