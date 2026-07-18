using System.Runtime.InteropServices;

namespace plasmalangswitch;

[StructLayout(LayoutKind.Sequential)]
public struct TimeVal
{
    public IntPtr TvSec;
    public IntPtr TvUsec;
}