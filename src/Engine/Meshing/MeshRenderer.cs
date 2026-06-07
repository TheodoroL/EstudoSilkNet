using GameEngine.Core;
using GameEngine.Rendering;
using Silk.NET.OpenGL;

namespace GameEngine.Meshing;

public class MeshRenderer
{
    public Mesh Mesh
    {
        get => _mesh;
        set
        {
            _mesh = value;
            Build();
            SetupMesh();
        }
    }

    // ==================================================

    private readonly GL _gl = Engine.GL;

    private Mesh _mesh = null!;

    private uint _vertexArrayObject;
    private uint _vertexBufferObject;

    private float[] _vertices = [];

    private uint _vertexCount;
    private uint _indexCount;

    private uint _vertexPointer;
    private uint _vertexStride;

    private const int _sizePos = 3;

    // ==================================================

    public void Draw(ShaderProgram shader)
    {
        _gl.BindVertexArray(_vertexArrayObject);
        _gl.DrawArrays(PrimitiveType.Triangles, 0, _vertexCount);
    }

    // ==================================================
    private void Build()
    {
        _vertexCount = (uint)_mesh.VertexCount;

        // --------------------------------------------------

        _vertexPointer = 0;
        
        _vertexStride = _sizePos;

        // --------------------------------------------------

        int vertexDataSize = (int)(_vertexCount * _sizePos);
        
        if (vertexDataSize > _vertices.Length)
        {
            Array.Resize(ref _vertices, vertexDataSize);
        }

        // --------------------------------------------------

        for (int i = 0; i < _vertexCount; i++)
        {
            _vertices[_vertexPointer++] = _mesh.Positions[i].X;
            _vertices[_vertexPointer++] = _mesh.Positions[i].Y;
            _vertices[_vertexPointer++] = _mesh.Positions[i].Z;
        }
    }   

    private void SetupMesh()
    {
        _vertexArrayObject = _gl.GenVertexArray();
        _gl.BindVertexArray(_vertexArrayObject);

        _vertexBufferObject = _gl.GenBuffer();
        _gl.BindBuffer(BufferTargetARB.ArrayBuffer, _vertexBufferObject);        
        unsafe
        {
            fixed (float* buf = _vertices)
            {
                _gl.BufferData(BufferTargetARB.ArrayBuffer, _vertexPointer * sizeof(float), buf, BufferUsageARB.StaticDraw);
            }
        }

        const VertexAttribPointerType type = VertexAttribPointerType.Float;
        const bool normalized = false;
        uint stride = _vertexStride * sizeof(float);
        uint pointer = 0;

        if (true)
        {
           const uint indexPos = 0;

            unsafe
            {
                _gl.VertexAttribPointer(indexPos, _sizePos, type, normalized, stride, (void*)pointer);
            }
            _gl.EnableVertexAttribArray(indexPos);             
        }
    }    
}
