using System.Text.RegularExpressions;

namespace plasmalangswitch;

internal class KeybardSearcher
{
    internal static string GetDeviceName()
    {
        try
        {
            if (!File.Exists("/proc/bus/input/devices")) return null;

            string content = File.ReadAllText("/proc/bus/input/devices");
            string[] devices = content.Split(["\n\n"], StringSplitOptions.RemoveEmptyEntries);

            foreach (var device in devices)
            {
                if ((device.Contains("EV=120013") || device.Contains("EV=12001f")) && device.Contains("Handlers="))
                {
                    var match = Regex.Match(device, @"event\d+");
                    if (match.Success) return $"/dev/input/{match.Value}";
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Keyboard search error: {ex.Message}");
        }
        return File.Exists("/dev/input/event2") ? "/dev/input/event2" : "/dev/input/event3";
    }
}