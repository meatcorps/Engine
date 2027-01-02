
using Prowl.Graphite;
using Prowl.Graphite.Rendering;
using Prowl.Graphite.ShaderDef;
using Prowl.Graphite.ShaderDef.Compiler;
using Silk.NET.Windowing;

namespace Meatcorps.Engine.Graphite.Config;

public class GraphiteConfig
{
    public GraphicsBackend Backend = GraphicsBackend.Vulkan;
    public GraphicsDeviceOptions Options;
    public SwapchainDescription Swapchain;
    public VulkanDeviceOptions VulkanOptions = default;

    public GraphicsAPI Api = new GraphicsAPI(ContextAPI.Vulkan, ContextProfile.Core, ContextFlags.ForwardCompatible, new(2, 1));
    public GlslCompilerOptions CompilerOptions { get; init; } = new GlslCompilerOptions();
    public bool AllowResize = false;
    
    public RendererOptions RendererOptions { get; init; } = new RendererOptions
    {
        Threading = RenderThreading.Inline,
        Compile = CompilePolicy.Sync
    };
    
    public GraphiteConfig()
    {
        Options = new GraphicsDeviceOptions
        {
            PreferDepthRangeZeroToOne = true
        };

        Swapchain = new SwapchainDescription
        {
            VSync = VSyncMode.Adaptive
        };
    }
}