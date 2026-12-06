using System.Collections.Concurrent;
using Newtonsoft.Json;
using PBG.Compilation;
using PBG.Core;
using PBG.Data;
using PBG.Graphics;
using PBG.Helper;
using PBG.MathLibrary;
using PBG.Pipes;
using PBG.Rendering;
using PBG.UI;

namespace PBG.Editor;

public class EditorMenu : ScriptingNode
{
    public const int CONSOLE_LINE_COUNT = 1000;

    public static EditorMenu Instance = null!;
    public static int? EngineFps = null;

    public UIController _controller = null!;
    public bool Run = false;
    public Descriptor[] Descriptors = [];
    public Texture[] EngineTextures = [];

    private UIElementBase _ui;
    private UIText _engineFpsText;
    private UICol _engineTexture;
    private UIImg _logo;
    private UIVCol _overlayMessage;
    private UIText _engineLoading;
    private UIField _searchField;
    private UIText _searchCount;
    private UIVCol _searchCol;
    private UIVScroll _engineMessagesScroll;

    private bool _isLogoAnimationPlaying = false;
    private float _logoAnimationTime = 0f;


    private float? _noticeTime = null;

    private bool _search = false;
    private float _searchTime = 0;

    private uint _frameSerialAtTextureSet;

    public UIVScroll HierarchyScroll = null!;
    public UIVScroll ComponentsScroll = null!;

    public static bool Focused = false;
    private static bool _setFocused = false;

    public static int GameWidth => (int)(Instance?._engineTexture?.SizeX ?? GameWindow.Width);
    public static int GameHeight => (int)(Instance?._engineTexture?.SizeY ?? GameWindow.Height);
    public static int GameOffsetX => (int)(Instance?._engineTexture?.Origin.X ?? 0);
    public static int GameOffsetY => (int)(Instance?._engineTexture?.Origin.Y ?? 0);

    public static string CurrentNodePath = "";

    public static float Saturation = 1f;

    private List<EngineMessage> _engineMessages = [];

    private ConcurrentQueue<EngineMessage> _addMessages = [];
    private float _time = 0;

    private int _consoleHeight = 260;

    public struct EngineMessage
    {
        private static Color _messageColor = new("#FFFFFF");
        private static Color _warningColor = new("#ffec45");
        private static Color _errorColor = new("#ff4545");
        private static Color _informationColor = new("#55A6FF");

        public EngineMessageType Type;
        public string Message;

        public (Color color, int iconIndex, string text) GetMessageData() => _messageTypeData[Type];

        static readonly Dictionary<EngineMessageType, (Color color, int iconIndex, string text)> _messageTypeData = new()
        {
            { EngineMessageType.Output,  (_messageColor,     51, "Output") },
            { EngineMessageType.Warning, (_warningColor,     52, "Warning") },
            { EngineMessageType.Error,   (_errorColor,       53, "Error") },
            { EngineMessageType.Info,    (_informationColor, 54, "Info") },
        };
    }

    public enum EngineMessageType
    {
        Output,
        Warning,
        Error,
        Info
    }

    public EditorMenu()
    {
        Instance = this;
    }

    void Start()
    {
        Console.WriteLine("Created ui");
        _controller = Transform.GetComponent<UIController>();

        _ui = GetUI();
        _controller.AddElement(_ui);

        _overlayMessage.Animation = new();

        _overlayMessage.Animation.SetTranslation((0, 100));
        _overlayMessage.Animation.SetTranslationDuration(1);
        _overlayMessage.Animation.SetTranslationEase(EaseEffect.GetEaseEffect(Rendering.EasingType.EaseInOut));

        ProcessManager.OnProcessOutput += AddOutput;
    } 

    private void AddOutput(string message)
    {
        EngineMessageType type = EngineMessageType.Output;
        if (message.Contains("error", StringComparison.OrdinalIgnoreCase))
            type = EngineMessageType.Error;
        else if (message.Contains("warning", StringComparison.OrdinalIgnoreCase))
            type = EngineMessageType.Warning;
        else if (message.Contains("info", StringComparison.OrdinalIgnoreCase))
            type = EngineMessageType.Info;

        EngineMessage engineMessage = new()
        {
            Type = type,
            Message = message
        };
        
        AddMessage(engineMessage);
    }

    private void AddError(string message) 
    {
        EngineMessage engineMessage = new()
        {
            Type = EngineMessageType.Error,
            Message = message
        };

        AddMessage(engineMessage);
    }

    private void AddMessage(EngineMessage message)
    {
        if (_engineMessages.Count > 100)
        {
            _engineMessages.RemoveAt(0);
        }

        _engineMessages.Add(message);
        _addMessages.Enqueue(message);
    }


    void Update()
    {
        if (GameTime.FpsUpdated)
        {
            _fps?.UpdateText(GameTime.Fps);
        }

        if (GameWindow.EngineLoadingProgress != null)
        {
            var progress = (GameWindow.EngineLoadingProgress.Value * 100).floorToInt();
            _engineLoading?.UpdateText($"Progress: {progress}%");
        }

        if (_search && GameTime.TotalTime > _searchTime + 0.3f)
        {
            _search = false;
            GameWindow.Send(new CommandBuilder(CommandType.SearchClass, 0).Append(_searchField.GetTrimmedText()));
        }

        if (Input.IsMousePressed(MouseButton.Left) && GameWindow.GetCursorState() == CursorMode.Normal && !_setFocused)
        {
            Focused = false;
        }

        if (GameTime.TotalTime > _time + 0.25f)
        {
            bool update = _addMessages.Count > 0;
            while (_addMessages.TryDequeue(out var message))
            {
                if (_engineMessagesScroll.ChildElements.Count >= CONSOLE_LINE_COUNT)
                {
                    _engineMessagesScroll.ChildElements[0].Delete();
                }

                (Color hex, int icon, string typeS) = message.GetMessageData();

                var element = new UICol(w_full, grow_children, blank_full, min_h_[40])[
                    LightHsep,
                    new UIText("index", "999", middle_left, top_[7], right_[2], fs_[0.9f], top_right),
                    new UIImg(w_[30], h_[30], top_[5], left_[5], icon_[icon], rgba_v4_[hex]),
                    new UIText("type", typeS, fs_[1.1f], left_[40], top_[7], mc_[7]),
                    new UIText("text", message.Message, text_fit_parent, top_[24], left_[40], padding_bottom_[5]),
                    BlackHsep.Style(bottom_left)
                ];

                _engineMessagesScroll.AddElement(element);
            }
            

            if (update)
            {
                for (int i = 0; i < _engineMessagesScroll.ChildElements.Count; i++)
                {
                    _engineMessagesScroll.ChildElements[i].GetElement<UIText>()?.UpdateText(i);
                }
                
                if (_engineMessagesScroll.IsAtMaxScrollPosition)
                    _engineMessagesScroll.QueueScrollToTop();
            }
        }

        if (EngineFps != null)
        {
            _engineFpsText.UpdateText(EngineFps);
            EngineFps = null;
        }

        if (_isLogoAnimationPlaying && _logo.Animation?.AnimationRotationData?.AnimationData == null)
        {
            _logo.AnimationRotation = 0;
            _logo.AnimationEnter();
        }

        if (_noticeTime != null && GameTime.TotalTime >= _noticeTime)
        {
            _overlayMessage?.AnimationExit();
            _noticeTime = null;
        }

        _setFocused = false;
    }

    void Resize()
    {
        UpdateDescriptors();
    }

    public void UpdateDescriptors()
    {
        /*
        foreach (var descriptor in Descriptors)
        {
            descriptor.UniformMatrix4(ImageShader.Model, Matrix4.CreateTranslation((_engineTexture.Origin.X, _engineTexture.Origin.Y, 0.1f)));
            descriptor.UniformMatrix4(ImageShader.Projection, _controller.GetProjection());
            descriptor.Uniform2(ImageShader.Size, _engineTexture.Size);
            descriptor.Uniform1(ImageShader.Saturation, 1f);
        }
        */
    }

    void Render()
    {
        
        if (!GFX.IsSharedImageGenerationCurrent)
            return;

        uint frameSerial = unchecked((uint)Game.FrameIndex.Value);
        if (frameSerial == 0 || frameSerial == _frameSerialAtTextureSet || Descriptors.Length == 0)
            return;

        int frameIndex = (int)((frameSerial - 1) % (uint)Descriptors.Length);
        GFX.RequestSharedImageFrame(frameSerial);

        if (!Run)
            return;

        UIController.BindFramebuffer();

        ImageShader.Shader.Bind();

        var descriptor = Descriptors[frameIndex];

        descriptor.Bind();

        descriptor.UniformMatrix4(ImageShader.Model, Matrix4.CreateTranslation((_engineTexture.Origin.X, _engineTexture.Origin.Y, _engineTexture.LocalTransform.Z + 0.0001f)));
        descriptor.UniformMatrix4(ImageShader.Projection, _controller.GetProjection());
        descriptor.Uniform2(ImageShader.Size, _engineTexture.Size);
        descriptor.Uniform1(ImageShader.Saturation, Saturation);

        GFX.Draw(6, 1, 0, 0);

        UIController.UnbindFramebuffer();
    }

    public void SetEditorTextures(int width, int height, Texture[] textures)
    {
        GFX.WaitIdle();
        uint currentFrameSerial = unchecked((uint)Game.FrameIndex.Value);
        _frameSerialAtTextureSet = GFX.IsSharedImageFrameSubmitted(currentFrameSerial) ? currentFrameSerial : 0;

        for (int i = 0; i < EngineTextures.Length; i++)
        {
            Descriptors[i].Dispose();
            EngineTextures[i].Dispose();
        }

        EngineTextures = new Texture[textures.Length];
        Descriptors = new Descriptor[textures.Length];

        for (int i = 0; i < textures.Length; i++)
        {
            var texture = textures[i];
            var descriptor = ImageShader.Shader.GetDescriptorSet();

            descriptor.BindTexture(texture, 2);

            EngineTextures[i] = texture;
            Descriptors[i] = descriptor;
        }

        UpdateDescriptors();

        Run = true;
    }

    public static int HeaderGray = 35;

    public static UIElementBase LightVsep => new UIImg(h_full, w_[1], blank_full_g_[60]);
    public static UIElementBase BlackVsep => new UIImg(h_full, w_[1], blank_full_g_[20]);

    public static UIElementBase LightHsep => new UIImg(w_full, h_[1], blank_full_g_[60]);
    public static UIElementBase BlackHsep => new UIImg(w_full, h_[1], blank_full_g_[20]);
    
    private UIElementBase _nav;
    private UIElementBase _start;
    private UIElementBase _stop;
    private UIElementBase _reload;
    private UIText _fps;

    public void ShowScreen()
    {
        Saturation = 1f; 

        Run = true;
    }

    private void OnStart()
    {
        _start?.SetVisible(false);
        _reload?.SetVisible(true);
        _stop?.SetVisible(true);
        _nav?.ApplyChanges(UIChange.Scale);
        
        _logo.AnimationEnter();
        _isLogoAnimationPlaying = true;
        _logoAnimationTime = GameTime.TotalTime;

        ProcessManager.Reload(); 

        Run = false;
    }

    private void OnReload()
    {
        _overlayMessage?.SetVisible(false);

        _isLogoAnimationPlaying = true;

        ProcessManager.Reload(); 
        Saturation = 0.3f;

        Run = false;
    }

    private void OnStop()
    {
        _start?.SetVisible(true);
        _reload?.SetVisible(false);
        _stop?.SetVisible(false);
        _nav?.ApplyChanges(UIChange.Scale);

        _overlayMessage?.AnimationEnter();
        _noticeTime = GameTime.TotalTime + 2;

        _isLogoAnimationPlaying = false;

        ProcessManager.Stop(); 
        Saturation = 0.3f; 

        Run = false;
    }

    UIElementBase GetUI() =>
        new UIVCol(w_full, h_full, blank_full_g_[30])[
            new UICol(w_full, h_[30])[
                new UIHCol(w_full, h_[30], spacing_[10], ignore_invisible)[
                    new UIText("PBG EDITOR", middle_left, left_[10], fs_[1.5f], bg_white),
                    new UIHCol(invisible, h_full_minus_[6], middle_left, blank_full, hex_["#2d5a3d"], border_ui_[2, 2, 2, 2], border_color_["#3d7a4d"], grow_children, border_[5, 0, 5, 0], spacing_[5])
                    .OnClick(_ => OnReload())[
                        new UIText("Reload", middle_left, left_[3], fs_[1.2f], bg_white),
                        new UIButton(middle_left, icon_[24], w_[15], h_[15], bg_white)
                    ].Out(out _reload),
                    new UIHCol(h_full_minus_[6], middle_left, blank_full, hex_["#2d5a3d"], border_ui_[2, 2, 2, 2], border_color_["#3d7a4d"], grow_children, border_[5, 0, 5, 0], spacing_[5])
                    .OnClick(_ => OnStart())[
                        new UIText("Start", middle_left, left_[3], fs_[1.2f], bg_white),
                        new UIButton(middle_left, icon_[0], w_[15], h_[15], bg_white)
                    ].Out(out _start),
                    new UIHCol(invisible, h_full_minus_[6], middle_left, blank_full, hex_["#833021"], border_ui_[2, 2, 2, 2], border_color_["#b44835"], grow_children, border_[5, 0, 5, 0], spacing_[5])
                    .OnClick(_ => OnStop())[
                        new UIText("Stop", middle_left, left_[3], fs_[1.2f], bg_white),
                        new UIButton(middle_left, icon_[9], w_[15], h_[15], bg_white)
                    ].Out(out _stop)
                ].Out(out _nav),
                new UIText("", mc_[4], middle_right, right_[10]).Out(out _fps)
            ],
            BlackHsep,
            new UIHCol(w_full, h_full)[
                new UIVCol(w_[239], h_full)[
                    LightHsep,
                    new UICol(w_full, h_[30], blank_full_g_[HeaderGray])[
                        new UIText("HIERARCHY", middle_left, left_[7], bg_white, fs_[1.1f])
                    ],
                    BlackHsep,
                    new UIVScroll(mask_children, h_full_minus_[62], w_full, border_[2, 2, 2, 2]).Out(out HierarchyScroll)
                ],
                BlackVsep,
                new UIVCol(w_full_minus_[480], h_full)[
                    new UICol(mask_children, w_full, h_full_minus_[(int)_consoleHeight + 30], blank_full_g_[10]).Out(out _engineTexture).OnClick(_ => { Focused = true; _setFocused = true; })[
                        new UICol(top_[5], blank_full_g_[30], depth_[20], left_[5], border_[5, 5, 5, 5], alpha_[30], grow_children)[
                            new UIText("", mc_[5]). Out(out _engineFpsText)
                        ],
                        new UIImg("logo", middle_center, icon_[31], gray_[20], w_[100], h_[100]).Out(out _logo),
                        new Run(() =>
                        {
                            _logo.Animation = new();
                            _logo.Animation.SetRotation(360f);
                            _logo.Animation.SetRotationEaseIn(EaseEffect.GetEaseEffect(Rendering.EasingType.EaseInOut));
                            _logo.Animation.SetRotationDurationIn(1);
                            _logo.Animation.SetRotationDurationOut(0);
                        }),
                        new UIVCol(top_center, depth_[20], bottom_[100],  blank_full_g_[30], w_[300], h_[100]).Out(out _overlayMessage)[
                            LightHsep,
                            new UICol(w_full, h_[30], blank_full_g_[HeaderGray])[
                                new UIText("EDITOR NOTICE", middle_center)
                            ],
                            BlackHsep,
                            new UICol(w_full, h_[68])[
                                new UIText("The engine is currently stopped", top_[5], left_[5], text_fit_parent)
                            ]
                        ]
                    ],
                    new UICol(w_full, h_[(int)_consoleHeight])[
                        new UIImg(w_full, h_[10], blank_full_g_[50], alpha_[0], hover_color_[(0, 0, 0, 0), (0.5f, 0.5f, 0.5f, 0.5f)], hover_color_duration_[0.1f]).OnHold(img => {
                            
                            if (img.ParentElement == null || _engineTexture == null || !Input.MouseMoved)
                                return;

                            var parent = img.ParentElement;

                            _consoleHeight -= (int)Input.MouseDelta.Y;

                            _engineTexture.Style(h_full_minus_[_consoleHeight + 30]);
                            parent.Style(h_[_consoleHeight]);

                            parent.ParentElement?.QueueAlign();
                            parent.ParentElement?.QueueUpdateTransformation();
                            parent.ParentElement?.QueueUpdateScaling();
                        }).OnRelease(_ =>
                        {
                            GameWindow.Send(new CommandBuilder(CommandType.Resize, 0).Append(GameWidth, GameHeight));
                        }),
                        new UICol(w_full, h_[30], blank_full_g_[HeaderGray])[
                            new UIHCol(middle_center, w_full_minus_[10], h_[20])[
                                new UICol(w_[20], h_[20], blank_sharp_g_[50], alpha_[0], hover_color_[(0, 0, 0, 0), (0.5f, 0.5f, 0.5f, 0.5f)], hover_color_duration_[0.1f]).OnClick(_ =>
                                {
                                    _engineMessagesScroll.QueueScrollToTop();
                                })[
                                    new UIImg(w_[20], h_[20], icon_[5], bg_white)
                                ]
                            ]
                        ],
                        new UIVScroll(bottom_left, w_full, h_full_minus_[30], scroll_speed_[100], mask_children).Out(out _engineMessagesScroll)
                    ]
                ],
                BlackVsep,
                new UIVCol(w_[239], h_full)[
                    LightHsep,
                    new UICol(w_full, h_[30], blank_full_g_[HeaderGray])[
                        new UIText("INSPECTOR", middle_left, left_[7], bg_white, fs_[1.1f])
                    ],
                    BlackHsep,
                    new UICol(top_center, w_full_minus_[10], h_[20], top_[5], padding_bottom_[5], blank_full_g_[10])[
                        new UIField("", mc_[100], middle_left, left_[5], bg_white, fs_[1.1f])
                        .Out(out _searchField)
                        .OnTextChange(field =>
                        {
                            if (field.GetTrimmedText().Length > 0)
                            {
                                var text = field.ParentElement?.QueryElement("placeholder");
                                text?.SetVisible(false);
                            }
                            else
                            {
                                var text = field.ParentElement?.QueryElement("placeholder");
                                text?.SetVisible(true);
                            }
                            _search = true;
                            _searchTime = GameTime.TotalTime;
                        }),
                        new UIText("placeholder", "Search classes", middle_left, left_[5], hex_["#919191bb"], fs_[1.1f])
                    ],
                    BlackHsep,
                    new UICol(w_full, h_[19], blank_full_g_[25])[
                        new UIText("SUGGESTIONS", middle_left, left_[5], gray_[50]),
                        new UIText("0", middle_right, right_[5], gray_[50]).Out(out _searchCount)
                    ],
                    new UIVCol(min_h_[0], grow_children, w_full, blank_full_g_[25]).Out(out _searchCol),
                    BlackHsep,
                    new UIVScroll(mask_children, scroll_speed_[20], h_calc_[parentSize => Game.Height - _searchCol.BottomLeft.Y, 30], border_bottom_[5], w_full, min_h_[30]).Out(out ComponentsScroll)
                ]
            ],
            LightHsep
        ];

    public void GenerateSearch(string json)
    {
        ClassesSearchJson? graph = JsonHelper.Parse<ClassesSearchJson>(json);
        
        _searchCol.DeleteChildren();
        graph?.GenerateClasses(_searchCol);
        _searchCount.UpdateText(""+(graph?.Classes?.Count ?? 0));

        ComponentsScroll.ParentElement?.QueueUpdateTransformation();
        ComponentsScroll.ParentElement?.QueueUpdateScaling();
    }

    public void GenerateHierarchy(string json)
    {
        SceneGraph? graph = JsonHelper.Parse<SceneGraph>(json);
        
        HierarchyScroll.DeleteChildren();
        HierarchyScroll.Dataset.Remove("selected");
        graph?.GenerateNodes(HierarchyScroll);
    }

    public InspectorBase Inspector = new();

    public void GenerateComponents(string json)
    {
        Console.WriteLine(json);

        JsonComponentsGraph? graph = JsonHelper.Parse<JsonComponentsGraph>(json);

        ComponentsScroll.DeleteChildren();

        Inspector.Dispose();

        if (graph != null)
        {
            Inspector = graph.GenerateInspectorTree(); 
            Inspector.GenerateUI(ComponentsScroll);
        }
    }

    public void GenerateClassInfo(string json)
    {
        ClassInfosJson? graph = JsonHelper.Parse<ClassInfosJson>(json);
        
        ComponentsScroll.DeleteChildren();
        graph?.GenerateNodes(ComponentsScroll);
    }
}