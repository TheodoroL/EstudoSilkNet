using GameEngine.Core;
using GameEngine.Inputs;
using GameEngine.Mathematics;
using GameEngine.Meshing;
using GameEngine.Rendering;
using Silk.NET.Maths;
using Silk.NET.OpenGL;

namespace LearnSilkNET;

public class Game : Engine
{
    private ShaderProgram _shader = null!;
    private MeshRenderer _meshRenderer = null!;

    protected override void OnLoad()
    {
        base.OnLoad();

        // --------------------------------------------------

        _gl.ClearColor(0.2f, 0.3f, 0.3f, 1.0f);

        // --------------------------------------------------   

        _shader = new ShaderProgram("base");
             
        // --------------------------------------------------        

        Vector3[] positions =
        {
            new Vector3(-0.5f, -0.5f, 0.0f),
            new Vector3( 0.5f, -0.5f, 0.0f),
            new Vector3( 0.0f,  0.5f, 0.0f)
        };

        Mesh mesh = new Mesh();

        mesh.Positions = positions;
        
        _meshRenderer = new MeshRenderer();
        _meshRenderer.Mesh = mesh;
    }

    protected override void OnResize(Vector2D<int> newSize)
    {
        base.OnResize(newSize);

        // --------------------------------------------------
    }

    protected override void OnUpdate(double deltaTime)
    {
        base.OnUpdate(deltaTime);

        // --------------------------------------------------

        if (Input.GetKey(KeyCode.Escape))
        {
            Close();
        }
    }

    protected override void OnRender(double deltaTime)
    {
        base.OnRender(deltaTime);

        // --------------------------------------------------

        _gl.Clear(ClearBufferMask.ColorBufferBit);

        // --------------------------------------------------

        _shader.Use();

        // --------------------------------------------------

        _meshRenderer.Draw(_shader);
    }

    protected override void OnClosing()
    {
        base.OnClosing();

        // --------------------------------------------------
    }
}
