using System.Runtime.InteropServices;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Data;

namespace Meatcorps.Engine.Graphite.Utilities;

public class MacOsVulkanWorkaround: IDisposable
{
    private LifeCycleStageHandle? _handle;

    public MacOsVulkanWorkaround()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            _handle = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!
                .Register(DefaultLifeCycleStages.PreInitialization, OnPreInitialization, 0, "*", true);
    }

    private delegate void GlfwInitVulkanLoader(IntPtr vkGetInstanceProcAddr);

    // GLFW 3.4 on macOS only looks for libvulkan.1.dylib (the Vulkan SDK loader), so it can't find the
    // MoltenVK that Silk.NET ships. glfwInitVulkanLoader lets us hand it MoltenVK's vkGetInstanceProcAddr
    // directly, but Silk.NET doesn't bind it, so it's resolved by hand. Must run before glfwInit.
    private void OnPreInitialization(float obj)
    {
        var moltenVk = NativeLibrary.Load(Path.Join(AppContext.BaseDirectory, "runtimes/osx/native/libMoltenVK.dylib"));
        var getInstanceProcAddr = NativeLibrary.GetExport(moltenVk, "vkGetInstanceProcAddr");

        var glfw = Silk.NET.GLFW.Glfw.GetApi();
        var initVulkanLoader = glfw.Context.GetProcAddress("glfwInitVulkanLoader");
        Marshal.GetDelegateForFunctionPointer<GlfwInitVulkanLoader>(initVulkanLoader)(getInstanceProcAddr);
    }

    public void Dispose()
    {
        _handle?.Dispose();
    }
}