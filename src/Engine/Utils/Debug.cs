using System.Drawing;

namespace GameEngine.Utils;

public class Debug
{
    public static void Log(object message)
    {
        WriteLine(message);
    }

    public static void LogWarning(object message)
    {
        WriteLine(message, ConsoleColor.Yellow);
    }
    
    public static void LogError(object message)
    {
        WriteLine(message, ConsoleColor.Red);
    }

    public static void WriteLine(object message, ConsoleColor? color = null)
    {
        Console.Write(DateTime.Now.ToString("[HH:mm:ss] "));

        Console.ForegroundColor = color ?? Console.ForegroundColor;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}
