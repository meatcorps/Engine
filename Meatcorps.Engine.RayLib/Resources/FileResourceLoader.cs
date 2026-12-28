using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Jobs;
using Meatcorps.Engine.RayLib.Interfaces;
using Raylib_cs;

namespace Meatcorps.Engine.RayLib.Resources;

public class FileResourceLoader : IRaylibResource
{
    private bool _isResourceManagerLoaded;
    private Dispatcher _dispatcher =>
        GlobalObjectManager.ObjectManager.Get<Dispatcher>()!;

    public bool Exists(string path)
    {
        return File.Exists(path);
    }

    public bool DirectoryExists(string path)
    {
        return Directory.Exists(path);
    }

    public string[] GetFiles(string path, string searchPattern, SearchOption searchOption)
    {
        return Directory.GetFiles(path, searchPattern, searchOption);
    }

    public async Task<Image> LoadImage(string path)
    {
        Image image = default;
        await _dispatcher.AddTaskToMainThread(() => image = Raylib.LoadImage(path));
        return image;
    }

    public async Task<Texture2D> LoadTexture(string path)
    {
        Texture2D texture2D = default;
        await _dispatcher.AddTaskToMainThread(() => texture2D = Raylib.LoadTexture(path));
        return texture2D;
    }

    public async Task<Font> LoadFontEx(string fileName, int fontSize, int[]? codepoints, int codepointCount)
    {
        Font font = default;
        await _dispatcher.AddTaskToMainThread(() =>
            font = Raylib.LoadFontEx(fileName, fontSize, codepoints, codepointCount));
        return font;
    }

    public async Task<Wave> LoadWave(string path)
    {
        Wave wave = default;
        await _dispatcher.AddTaskToMainThread(() => wave = Raylib.LoadWave(path));
        return wave;
    }

    public async Task<Sound> LoadSound(string path)
    {
        Sound sound = default;
        await _dispatcher.AddTaskToMainThread(() => sound = Raylib.LoadSound(path));
        return sound;
    }

    public async Task<Music> LoadMusic(string path)
    {
        Music music = default;
        await _dispatcher.AddTaskToMainThread(() => music = Raylib.LoadMusicStream(path));
        return music;
    }

    public async Task<Model> LoadModel(string path)
    {
        Model model = default;
        await _dispatcher.AddTaskToMainThread(() => model = Raylib.LoadModel(path));
        return model;
    }

    public async Task<Shader> LoadShader(string? vertexPath, string? fragmentPath)
    {
        Shader shader = default;
        await _dispatcher.AddTaskToMainThread(() => shader = Raylib.LoadShader(
            string.IsNullOrWhiteSpace(vertexPath) ? null : vertexPath,
            string.IsNullOrWhiteSpace(fragmentPath) ? null : fragmentPath
        ));
        return shader;
    }

    public string LoadText(string path)
    {
        return File.ReadAllText(path);
    }

    public byte[] LoadBytes(string path)
    {
        return File.ReadAllBytes(path);
    }
}