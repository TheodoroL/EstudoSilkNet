using GameEngine.Mathematics;

namespace GameEngine.Meshing;

public class Mesh
{
    public Vector3[] Positions
    {
        get => _positions;
        set
        {
            _positions = value;
            _vertexCount = value.Length;
        }
    }

    public int VertexCount => _vertexCount;

    // ==================================================

    private Vector3[] _positions = [];

    private int _vertexCount;

    // ==================================================

    public void Clear()
    {
        Positions = Array.Empty<Vector3>();

        _vertexCount = 0;
    }

    public void SetPositions(List<Vector3> inPositions)
    {
        _positions = inPositions.ToArray();

        _vertexCount = inPositions.Count;
    }        
}
