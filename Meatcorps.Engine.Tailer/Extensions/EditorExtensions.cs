using System.Runtime.CompilerServices;
using Prowl.OrigamiUI;

namespace Meatcorps.Engine.Tailer.Extensions;

public static class CodeEditorExtensions
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_revealCaret")]
    private static extern ref bool GetRevealCaret(CodeEditor editor);

    public static void AppendText(this CodeEditor editor, string content)
    {
        ref var revealCaret = ref GetRevealCaret(editor);
        var previous = revealCaret;

        editor.Document.Insert(editor.Document.EndPosition, content);

        revealCaret = previous;
    }
}