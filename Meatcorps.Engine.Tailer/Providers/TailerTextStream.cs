using System.Text;

namespace Meatcorps.Engine.Tailer.Providers;

public class TailerTextStream: IDisposable
{
    private readonly string _location;
    private string _content;
    private long _previousPosition;
    private bool _running;
    
    private readonly Decoder _decoder = Encoding.UTF8.GetDecoder();
    private readonly byte[] _byteBuffer = new byte[8192];
    private readonly char[] _charBuffer = new char[Encoding.UTF8.GetMaxCharCount(8192)];
    
    public Exception? Error { get; private set; }
    
    public TailerTextStream(string location)
    {
        _location = location;
    }

    public void Start()
    {
        _running = true;
        _ = Task.Run(Monitor);
    }
    
    public string Content => _content;
    
    public event Action<string, bool>? OnNewContent;

    public async Task Monitor()
    {
        while (_running)
        {
            try
            {
                var fileSize = new FileInfo(_location).Length;

                if (fileSize < _previousPosition)
                {
                    _previousPosition = 0;
                    _decoder.Reset();
                }

                using var stream = File.Open(_location, FileMode.Open, FileAccess.Read,
                    FileShare.ReadWrite | FileShare.Delete);

                var reset = _previousPosition == 0;
                var content = await ReadNewContent(stream);

                if (content.Length > 0)
                {
                    OnNewContent?.Invoke(content, reset);
                    _content += content;
                }

                Error = null;
            }
            catch (Exception e)
            {
                Error = e;
            }
            finally
            {
                await Task.Delay(1000);
            }

        }
    }
    
    private async Task<string> ReadNewContent(FileStream stream)
    {
        var builder = new StringBuilder();

        stream.Seek(_previousPosition, SeekOrigin.Begin);

        int bytesRead;
        while ((bytesRead = await stream.ReadAsync(_byteBuffer.AsMemory())) > 0)
        {
            var charsRead = _decoder.GetChars(
                _byteBuffer, 0, bytesRead, _charBuffer, 0, flush: false);

            builder.Append(_charBuffer, 0, charsRead);
            _previousPosition += bytesRead;
        }

        return builder.ToString();
    }

    public void Dispose()
    {
        _running = false;
    }
}