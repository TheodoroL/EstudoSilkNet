using GameEngine.Core;
using GameEngine.Utils;
using Silk.NET.OpenGL;

namespace GameEngine.Rendering;

public class ShaderProgram
{
    private readonly GL _gl = Engine.GL;

    private uint _shaderProgram;

    public ShaderProgram(string path)
    {
        string vertexPath = $"res/Shaders/{path}/vertex.glsl";
        string fragmentPath = $"res/Shaders/{path}/fragment.glsl";
        SetupShader(vertexPath, fragmentPath);
    }

    public ShaderProgram(string vertexPath, string fragmentPath)
    {
        SetupShader(vertexPath, fragmentPath);
    }

    private void SetupShader(string vertexPath, string fragmentPath)
    {
       string vertexShaderSource = File.ReadAllText(vertexPath);
       string fragmentShaderSource = File.ReadAllText(fragmentPath);

        uint vertexShader = _gl.CreateShader(ShaderType.VertexShader);
        _gl.ShaderSource(vertexShader, vertexShaderSource);
        _gl.CompileShader(vertexShader);

        int success;
        string infolog;

        _gl.GetShader(vertexShader, ShaderParameterName.CompileStatus, out success);
        if (success == 0)
        {
            infolog = _gl.GetShaderInfoLog(vertexShader);
            Debug.LogError("ERROR::SHADER::VERTEX::COMPILATION_FAILED\n" + infolog);
        }

        uint fragmentShader = _gl.CreateShader(ShaderType.FragmentShader);
        _gl.ShaderSource(fragmentShader, fragmentShaderSource);
        _gl.CompileShader(fragmentShader);

        _gl.GetShader(fragmentShader, ShaderParameterName.CompileStatus, out success);
        if (success == 0)
        {
            infolog = _gl.GetShaderInfoLog(fragmentShader);
            Debug.LogError("ERROR::SHADER::FRAGMENT::COMPILATION_FAILED\n" + infolog);
        }

        _shaderProgram = _gl.CreateProgram();
        _gl.AttachShader(_shaderProgram, vertexShader);
        _gl.AttachShader(_shaderProgram, fragmentShader);
        _gl.LinkProgram(_shaderProgram);

        _gl.GetProgram(_shaderProgram, ProgramPropertyARB.LinkStatus, out success);
        if (success == 0)
        {
            infolog = _gl.GetProgramInfoLog(_shaderProgram);
            Debug.LogError("ERROR::SHADER::PROGRAM::LINKING_FAILED\n" + infolog);
        }

        _gl.DeleteShader(vertexShader);
        _gl.DeleteShader(fragmentShader);
    }      
    
    public void Use()
    {
        _gl.UseProgram(_shaderProgram);
    }    
}
