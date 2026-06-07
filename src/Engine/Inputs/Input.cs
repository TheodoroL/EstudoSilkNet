using Silk.NET.Input;
using Silk.NET.Windowing;

namespace GameEngine.Inputs;

public class Input
{
    private static IKeyboard _keyboard = null!;

    // ==================================================

    private static HashSet<KeyCode> _keys = [];
    private static HashSet<KeyCode> _keysPrevious = [];

    // ==================================================

    private static readonly HashSet<KeyCode> _keysValid = Enum.GetValues<KeyCode>()
        .Where(key => key != KeyCode.Unknown)
        .ToHashSet();

    // ==================================================

    public static void Initialize(IWindow window)
    {
        IInputContext input = window.CreateInput();
        _keyboard = input.Keyboards[0];
    }

    public static void NewFrame()
    {
        _keysPrevious.Clear();

        foreach (KeyCode key in _keys)
        {
            _keysPrevious.Add(key);
        }

        // --------------------------------------------------

        _keys.Clear();

        if (_keyboard != null)
        {
            foreach (KeyCode key in _keysValid)
            {
                if (_keyboard.IsKeyPressed((Key)key))
                {
                    _keys.Add(key);
                }
            }
        }
    }

    // ==================================================

    public static bool GetKey(KeyCode key)
    {
        return _keys.Contains(key);
    }

    public static bool GetKeyDown(KeyCode key)
    {
        return _keys.Contains(key) && !_keysPrevious.Contains(key);
    }
    
    public static bool GetKeyUp(KeyCode key)
    {
        return !_keys.Contains(key) && _keysPrevious.Contains(key);
    }
}
