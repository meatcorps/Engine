using System.Runtime.InteropServices;

public static class MacWindowUtil
{
    private const string ObjC = "/usr/lib/libobjc.A.dylib";

    [DllImport(ObjC)]
    private static extern nint objc_getClass(string name);

    [DllImport(ObjC)]
    private static extern nint sel_registerName(string name);

    [DllImport(ObjC, EntryPoint = "objc_msgSend")]
    private static extern nint Send(nint receiver, nint selector);

    [DllImport(ObjC, EntryPoint = "objc_msgSend")]
    private static extern nint Send(nint receiver, nint selector, nint argument);

    [DllImport(ObjC, EntryPoint = "objc_msgSend")]
    private static extern nint SendString(nint receiver, nint selector,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string argument);

    [DllImport(ObjC, EntryPoint = "objc_msgSend")]
    private static extern void SendVoid(nint receiver, nint selector, nint argument);

    [DllImport(ObjC, EntryPoint = "objc_msgSend")]
    private static extern void Release(nint receiver, nint selector);

    public static void SetApplicationIcon(string path)
    {
        if (!OperatingSystem.IsMacOS())
            return;

        path = Path.GetFullPath(path);

        if (!File.Exists(path))
            throw new FileNotFoundException("Application icon not found.", path);

        var app = Send(objc_getClass("NSApplication"), sel_registerName("sharedApplication"));

        var nativePath = SendString(
            Send(objc_getClass("NSString"), sel_registerName("alloc")),
            sel_registerName("initWithUTF8String:"), path);

        nint image = 0;

        try
        {
            image = Send(
                Send(objc_getClass("NSImage"), sel_registerName("alloc")),
                sel_registerName("initWithContentsOfFile:"), nativePath);

            if (image == 0)
                throw new InvalidOperationException("Unable to load application icon.");

            SendVoid(app, sel_registerName("setApplicationIconImage:"), image);
        }
        finally
        {
            var release = sel_registerName("release");
            Release(image, release);
            Release(nativePath, release);
        }
    }
}