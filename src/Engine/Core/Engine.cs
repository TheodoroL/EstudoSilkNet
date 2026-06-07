using GameEngine.Inputs;
using GameEngine.Utils;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace GameEngine.Core;

public class Engine
{
    public static GL GL {get; private set;} = null!;

    // ==================================================

    protected IWindow _window = null!;
    protected GL _gl = null!;

    public void Run()
    {
        WindowOptions options = WindowOptions.Default;

        options.Size = new Vector2D<int>(800, 600);
        options.Title = "Learn Silk.NET";
        options.IsVisible = false;

        // --------------------------------------------------

        _window = Window.Create(options);

        // --------------------------------------------------

        _window.Load += OnLoad;
        _window.Resize += OnResize;
        _window.Update += OnUpdate;
        _window.Render += OnRender;
        _window.Closing += OnClosing;

        // --------------------------------------------------

        try
        {
            _window.Run();
        }
        catch
        {
            Debug.LogError("An error occurred while running the window.");
        }
    }

    public void Close()
    {
        _window.Close();
    }

    protected virtual void OnLoad()
    {
        _window.Center();
        _window.IsVisible = true;

        // --------------------------------------------------

        _gl = _window.CreateOpenGL();
        GL = _gl;

        // --------------------------------------------------

        Screen.Initialize(_window);
      Input.Initialize(_window);
    }

    protected virtual void OnResize(Vector2D<int> newSize)
    {
        _gl.Viewport(0, 0, (uint)Screen.Width, (uint)Screen.Height);
    }

    protected virtual void OnUpdate(double deltaTime)
    {
        Input.NewFrame();
    }

    protected virtual void OnRender(double deltaTime)
    {
        
    }

    protected virtual void OnClosing()
    {
        
    }
}
