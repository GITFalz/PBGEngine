using System.Diagnostics;
using System.Net.Sockets;
using System.Reflection;
using System.Threading.Tasks;
using PBG.Compilation;
using PBG.Core;
using PBG.Editor;
using PBG.Files;
using PBG.Graphics;
using PBG.MathLibrary;
using PBG.Pipes;
using PBG.Threads;
using PBG.UI;
using Silk.NET.Input;

namespace PBG;

public class Game : GameWindow
{
    public static SharedAtomicFloat? EngineLoadingProgress;

    public override void OnKeyDown(IKeyboard keyboard, Silk.NET.Input.Key key, int scanCode)
    {
        UIController.InputField((Data.Key)key);

        if (!EditorMenu.Focused)
            return;

        TrySend(new CommandBuilder(CommandType.KeyDown, (int)key));
    }

    public override void OnKeyUp(IKeyboard keyboard, Silk.NET.Input.Key key, int scanCode)
    {
        if (!EditorMenu.Focused)
            return;

        TrySend(new CommandBuilder(CommandType.KeyUp, (int)key));
    }
    
    public override void OnMouseMove(IMouse mouse, Vector2 position)
    {
        if (!EditorMenu.Focused)
            return;

        TrySend(new CommandBuilder(CommandType.MouseMove, 0).Append((int)position.X - EditorMenu.GameOffsetX, (int)position.Y - EditorMenu.GameOffsetY));
    }
    
    public override void OnMouseDown(IMouse mouse, Silk.NET.Input.MouseButton button)
    {
        if (!EditorMenu.Focused)
            return;

        TrySend(new CommandBuilder(CommandType.MouseDown, 0).Append((int)button));
    }
    
    public override void OnMouseUp(IMouse mouse, Silk.NET.Input.MouseButton button)
    {
        if (!EditorMenu.Focused)
            return;

        TrySend(new CommandBuilder(CommandType.MouseUp, 0).Append((int)button));
    }
    
    public override void OnScroll(IMouse mouse, ScrollWheel scroll)
    {
        if (!EditorMenu.Focused)
            return;

        TrySend(new CommandBuilder(CommandType.MouseWheel, 0).Append((int)scroll.X, (int)scroll.Y));
    }
    

    public override void OnLoad()
    {
        FrameIndex = new SharedAtomicInt("engine_frame", true);
        FrameConsumedIndex = new SharedAtomicInt("engine_consumed_frame", true);
        EngineLoadingProgress = new SharedAtomicFloat("engine_loading", true);

        Scene.LoadScene("Editor");

        Engine.CommandHelper.Add(CommandType.EngineFps, msg =>
        {
            int fps = msg.GetInt(0);
            EditorMenu.EngineFps = fps;
        });
        
        Engine.CommandHelper.Add(CommandType.SetCursor, msg =>
        {
            int key = msg.GetInt(0);
            CursorMode = (Data.CursorMode)key;
        });

        Engine.CommandHelper.Add(CommandType.Resize, msg =>
        {
            int width = msg.GetInt(0);
            int height = msg.GetInt(1);

            using var fdReceiver = new FdReceiver("/tmp/vk_share.sock");
            var fds = fdReceiver.Receive();
            int imageCount = GFX.SHARED_IMAGE_COUNT;
            if (fds.Count != imageCount * 3)
                throw new InvalidDataException($"Expected {imageCount} image FDs and {imageCount * 2} semaphore FDs, got {fds.Count}.");

            if (msg.Content.Length < 16)
                throw new InvalidDataException("Resize message is missing shared-image generation metadata.");

            uint baseFrameSerial = unchecked((uint)msg.GetInt(2));
            uint generation = unchecked((uint)msg.GetInt(3));
            GFX.ImportSharedImageSemaphores(fds.Skip(imageCount).ToArray(), imageCount, baseFrameSerial, generation);

            Console.WriteLine("resizing: " + width + " " + height);

            Texture[] textures = new Texture[imageCount];

            for (int i = 0; i < imageCount; i++)
            {
                int fd = fds[i];

                //Console.WriteLine("fd: " + fd);

                Texture texture = new(new() { Width = width, Height = height, IsExternalImage = true, Fd = fd, Format = Silk.NET.Vulkan.Format.B8G8R8A8Srgb });

                textures[i] = texture;
            }

            EditorMenu.Instance.SetEditorTextures(width, height, textures);
        });

        Engine.CommandHelper.Add(CommandType.Loaded, msg =>
        {
            Send(new CommandBuilder(CommandType.Resize, 0).Append(EditorMenu.GameWidth, EditorMenu.GameHeight));
            EditorMenu.Instance.ShowScreen();
        });

        Engine.CommandHelper.Add(CommandType.SceneHierarchy, msg =>
        {
            EditorMenu.Instance.GenerateHierarchy(msg.Content);
        });

        Engine.CommandHelper.Add(CommandType.NodeComponents, msg =>
        {
            EditorMenu.Instance.GenerateComponents(msg.Content);
        });

        Engine.CommandHelper.Add(CommandType.ClassInfo, msg =>
        {
            EditorMenu.Instance.GenerateClassInfo(msg.Content);
        });

        Engine.CommandHelper.Add(CommandType.SearchClass, msg =>
        {
            EditorMenu.Instance.GenerateSearch(msg.Content);
        });

        Engine.CommandHelper.Add(CommandType.ComponentFieldInfo, msg => 
        {
            Console.WriteLine(msg.Content);
            var field = JsonHelper.Parse<FieldJson>(msg.Content);
            if (field == null)
                return;

            var member = InspectorMember.ClickedMember;
            if (member != null && member.Collection != null)
            {
                member.Dispose();
                field.GenerateInspectorTreeChildren(member);
                member.GenerateChildUI(EditorMenu.Instance.ComponentsScroll);
            }

            EditorMenu.Instance.ComponentsScroll.QueueUpdateTransformation();
            EditorMenu.Instance.ComponentsScroll.QueueUpdateScaling();
        });
    }

    public override void OnResize(int width, int height)
    {
        TrySend(new CommandBuilder(CommandType.Resize, 0).Append(EditorMenu.GameWidth, EditorMenu.GameHeight));
    }

    public override void OnUpdate(double delta)
    {
        
    }

    public override void OnUnload()
    {
        ProcessManager.Close();
    }
}