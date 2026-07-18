using System.Runtime.InteropServices;

namespace plasmalangswitch;

internal class KeyboardTracker
{
    const ushort EV_KEY = 1;    
    const ushort KEY_LEFTCTRL = 29;
    const ushort KEY_LEFTSHIFT = 42;
    const ushort KEY_RIGHTCTRL = 97; 
    const ushort KEY_RIGHTSHIFT = 54;
    
    internal static void TrackDevice(string devicePath)
    {
        using var stream = new FileStream(devicePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        byte[] buffer = new byte[Marshal.SizeOf<InputEvent>()];

        bool ctrlPressed = false;
        bool shiftPressed = false;
        bool cleanCombination = false; 

        Console.WriteLine("Ctrl+Shift tracking...");

        while (true)
        {
            int read = stream.Read(buffer, 0, buffer.Length);
            if (read == 0) continue;

            var ev = MapBufferToStruct<InputEvent>(buffer);

            if (ev.Type == EV_KEY)
            {
                bool isCtrl = ev.KeyCode == KEY_LEFTCTRL || ev.KeyCode == KEY_RIGHTCTRL;
                bool isShift = ev.KeyCode == KEY_LEFTSHIFT || ev.KeyCode == KEY_RIGHTSHIFT;

                // pressed
                if (ev.PressValue == 1)
                {
                    if (isCtrl) ctrlPressed = true;
                    else if (isShift) shiftPressed = true;
                    else
                    {
                        cleanCombination = false;
                    }

                    if (ctrlPressed && shiftPressed && (isCtrl || isShift))
                    {
                        cleanCombination = true;
                    }
                }
                // double push
                else if (ev.PressValue == 2)
                {
                    if (!isCtrl && !isShift)
                    {
                        cleanCombination = false;
                    }
                }
                // release
                else if (ev.PressValue == 0)
                {
                    if (isCtrl) ctrlPressed = false;
                    if (isShift) shiftPressed = false;

                    if ((isCtrl || isShift) && cleanCombination)
                    {
                        DBus.SwitchToNextLayout();
                        
                        cleanCombination = false; 
                    }
                }
            }
        }

        static T MapBufferToStruct<T>(byte[] bytes) where T : struct
        {
            var handle = GCHandle.Alloc(bytes, GCHandleType.Pinned);
            try { return Marshal.PtrToStructure<T>(handle.AddrOfPinnedObject()); }
            finally { handle.Free(); }
        }
    }
}