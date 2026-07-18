

using System.Runtime.InteropServices;

namespace plasmalangswitch;

[StructLayout(LayoutKind.Sequential)]
public struct InputEvent
{
    public TimeVal Time;
    
    /// <summary>
    /// 1 - EV_KEY
    /// </summary>
    public ushort Type;
    public ushort KeyCode;

    /// <summary>
    /// 0 - released
    /// 1 - pressed
    /// 2 - double
    /// </summary>
    public int PressValue;
}