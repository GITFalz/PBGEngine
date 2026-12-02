using PBG.Graphics;
using Silk.NET.Vulkan;

namespace PBG.Helper;

[Shader("Utils_vulkan/Rectangle.vert", "editor/Image.frag")]
public static class ImageShader
{
    public static Shader Shader;

    [Uniform("ubo.model")] public static int Model;
    [Uniform("ubo.projection")] public static int Projection;
    [Uniform("ubo.size")] public static int Size;
    [Uniform("fubo.saturation")] public static int Saturation;

    public static ShaderInfo Settings(ShaderInfo info)
    {
        info.ColorBlendAttachment.ColorWriteMask = ColorComponentFlags.RBit | ColorComponentFlags.GBit | ColorComponentFlags.BBit | ColorComponentFlags.ABit;
        info.ColorBlendAttachment.BlendEnable = true;
        info.ColorBlendAttachment.SrcColorBlendFactor = BlendFactor.SrcAlpha;
        info.ColorBlendAttachment.DstColorBlendFactor = BlendFactor.OneMinusSrcAlpha;
        info.ColorBlendAttachment.ColorBlendOp = BlendOp.Add;
        info.ColorBlendAttachment.SrcAlphaBlendFactor = BlendFactor.One;
        info.ColorBlendAttachment.DstAlphaBlendFactor = BlendFactor.OneMinusSrcAlpha;
        info.ColorBlendAttachment.AlphaBlendOp = BlendOp.Add;

        return info;
    }
}