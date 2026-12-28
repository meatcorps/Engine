#nullable enable
using System.Numerics;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Data;
using Prowl.PaperUI;
using Silk.NET.Input;
using Silk.NET.Windowing;

namespace Meatcorps.Engine.Tailer.Driver;

public sealed class PaperInputDriver : IClipboardHandler, IDisposable
{
    private readonly HostLifeCycleBase _host;
    private readonly LifeCycleStageHandle[] _handles;
    private Paper _paper = null!;
    private IWindow _window = null!;
    private IKeyboard? _keyboard;
    private IMouse? _mouse;
    private bool _attached;
    private bool _disposed;

    public PaperInputDriver()
    {
        _host = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!;
        _handles =
        [
            _host.Register(DefaultLifeCycleStages.PostInitialization, Initialize, 20, "*", true),
            _host.Register(DefaultLifeCycleStages.PreClosing, Close, 80, "*", true)
        ];
    }

    private void Initialize(float _)
    {
        if (_attached) return;
        _paper = GlobalObjectManager.ObjectManager.Get<Paper>()!;
        _window = _host.ServiceContainer.Get<IWindow>()!;
        var input = _host.ServiceContainer.Get<IInputContext>()!;
        _attached = true;
        _window.FocusChanged += FocusChanged;
        _paper.SetClipboardHandler(this);

        if (input.Keyboards.Count > 0)
        {
            _keyboard = input.Keyboards[0];
            _keyboard.KeyDown += KeyDown;
            _keyboard.KeyUp += KeyUp;
            _keyboard.KeyChar += KeyChar;
        }

        if (input.Mice.Count > 0)
        {
            _mouse = input.Mice[0];
            _mouse.MouseMove += MouseMove;
            _mouse.MouseDown += MouseDown;
            _mouse.MouseUp += MouseUp;
            _mouse.Scroll += Scroll;
            _paper.OnCursorChange += ChangeCursor;
            _paper.OnCursorVisibilitySet += SetCursorVisible;
            MouseMove(_mouse, _mouse.Position);
        }
    }

    public string GetClipboardText() => _keyboard?.ClipboardText ?? string.Empty;

    public void SetClipboardText(string text)
    {
        if (_keyboard != null) _keyboard.ClipboardText = text;
    }

    private void FocusChanged(bool focused)
    {
        if (!focused)
        {
            _paper.ClearInput();
        }
        else if (_mouse != null)
            MouseMove(_mouse, _mouse.Position);
    }

    private void KeyDown(IKeyboard keyboard, Key key, int scanCode) => SetKey(key, true);
    private void KeyUp(IKeyboard keyboard, Key key, int scanCode) => SetKey(key, false);

    private void SetKey(Key key, bool pressed)
    {
        if (Keys.TryGetValue(key, out var mapped))
            _paper.SetKeyState(mapped, pressed);
    }

    private void KeyChar(IKeyboard keyboard, char character)
    {
        // Enter, Tab and Backspace are editor commands. Text follows the OS keyboard layout.
        if (!char.IsControl(character))
            _paper.AddInputCharacter(character.ToString());
    }

    // Both Silk pointer coordinates and Paper's layout use logical window units.
    private void MouseMove(IMouse mouse, Vector2 position) =>
        _paper.SetPointerState(PaperMouseBtn.Unknown, position.X, position.Y, false, true);

    private void MouseDown(IMouse mouse, MouseButton button) => SetButton(mouse, button, true);
    private void MouseUp(IMouse mouse, MouseButton button) => SetButton(mouse, button, false);

    private void SetButton(IMouse mouse, MouseButton button, bool pressed)
    {
        var mapped = button switch
        {
            MouseButton.Left => PaperMouseBtn.Left,
            MouseButton.Middle => PaperMouseBtn.Middle,
            MouseButton.Right => PaperMouseBtn.Right,
            MouseButton.Button4 => PaperMouseBtn.Button4,
            MouseButton.Button5 => PaperMouseBtn.Button5,
            MouseButton.Button6 => PaperMouseBtn.Button6,
            MouseButton.Button7 => PaperMouseBtn.Button7,
            MouseButton.Button8 => PaperMouseBtn.Button8,
            _ => PaperMouseBtn.Unknown
        };
        if (mapped == PaperMouseBtn.Unknown) return;

        var pos = mouse.Position;
        _paper.SetPointerPosition(pos.X, pos.Y);
        _paper.SetPointerState(mapped, pos.X, pos.Y, pressed, false);
    }

    private void Scroll(IMouse mouse, ScrollWheel wheel)
    {
        // A trackpad can send several events before Paper processes the frame.
        _paper.SetPointerWheel(_paper.PointerWheel + wheel.Y);
        _paper.SetPointerWheelX(_paper.PointerWheelX + wheel.X);
    }

    private void SetCursorVisible(bool visible)
    {
        var mode = visible ? CursorMode.Normal : CursorMode.Hidden;
        if (_mouse != null && _mouse.Cursor.IsSupported(mode))
            _mouse.Cursor.CursorMode = mode;
    }

    private void ChangeCursor(PaperCursor cursor)
    {
        var shape = cursor switch
        {
            PaperCursor.Text => StandardCursor.IBeam,
            PaperCursor.Pointer or PaperCursor.Grab or PaperCursor.Grabbing => StandardCursor.Hand,
            PaperCursor.Crosshair => StandardCursor.Crosshair,
            PaperCursor.ResizeHorizontal => StandardCursor.HResize,
            PaperCursor.ResizeVertical => StandardCursor.VResize,
            PaperCursor.ResizeNWSE => StandardCursor.NwseResize,
            PaperCursor.ResizeNESW => StandardCursor.NeswResize,
            PaperCursor.ResizeAll => StandardCursor.ResizeAll,
            PaperCursor.NotAllowed => StandardCursor.NotAllowed,
            _ => StandardCursor.Arrow
        };
        if (_mouse != null)
            _mouse.Cursor.StandardCursor = _mouse.Cursor.IsSupported(shape) ? shape : StandardCursor.Arrow;
    }

    private static readonly Dictionary<Key, PaperKey> Keys = BuildKeyMap();

    private static Dictionary<Key, PaperKey> BuildKeyMap()
    {
        var keys = new Dictionary<Key, PaperKey>
        {
            [Key.ControlLeft] = PaperKey.LeftControl, [Key.ControlRight] = PaperKey.RightControl,
            [Key.ShiftLeft] = PaperKey.LeftShift, [Key.ShiftRight] = PaperKey.RightShift,
            [Key.AltLeft] = PaperKey.LeftAlt, [Key.AltRight] = PaperKey.RightAlt,
            [Key.SuperLeft] = PaperKey.LeftSuper, [Key.SuperRight] = PaperKey.RightSuper,
            [Key.Equal] = PaperKey.Equals, [Key.GraveAccent] = PaperKey.Grave,
            [Key.BackSlash] = PaperKey.Backslash, [Key.KeypadEqual] = PaperKey.KeypadEquals,
            [Key.KeypadAdd] = PaperKey.KeypadPlus, [Key.KeypadSubtract] = PaperKey.KeypadMinus
        };

        // Silk and Paper use different numeric values, including the order of the digits.
        for (int i = 0; i <= 9; i++)
            keys[Enum.Parse<Key>($"Number{i}")] = Enum.Parse<PaperKey>($"Num{i}");

        foreach (var key in Enum.GetValues<Key>())
            if (key != Key.Unknown && Enum.TryParse<PaperKey>(key.ToString(), out var mapped))
                keys.TryAdd(key, mapped);

        return keys;
    }

    private void Close(float _)
    {
        if (!_attached) return;
        _attached = false;
        _window.FocusChanged -= FocusChanged;
        if (_keyboard != null)
        {
            _keyboard.KeyDown -= KeyDown;
            _keyboard.KeyUp -= KeyUp;
            _keyboard.KeyChar -= KeyChar;
            _keyboard = null;
        }
        if (_mouse != null)
        {
            _mouse.MouseMove -= MouseMove;
            _mouse.MouseDown -= MouseDown;
            _mouse.MouseUp -= MouseUp;
            _mouse.Scroll -= Scroll;
            _paper.OnCursorChange -= ChangeCursor;
            _paper.OnCursorVisibilitySet -= SetCursorVisible;
            _mouse = null;
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Close(0);
        foreach (var handle in _handles)
            handle.Dispose();
    }
}
