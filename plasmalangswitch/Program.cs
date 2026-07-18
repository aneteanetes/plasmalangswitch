using System.Runtime.InteropServices;

namespace plasmalangswitch
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("langswitch init...");

            string inputDevice = KeybardSearcher.GetDeviceName();
            if (string.IsNullOrEmpty(inputDevice))
            {
                Console.WriteLine("No device found.");
                return;
            }
            Console.WriteLine($"Device connected: {inputDevice}");
            
            KeyboardTracker.TrackDevice(inputDevice);
        }
    }
}