using Prowl.OrigamiUI;

namespace Meatcorps.Engine.Tailer;

public interface IMenubar
{
    string Title { get; }
    void Draw(ContextBuilder m);
    int Order { get; }
}