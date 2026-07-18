using System.Diagnostics;

namespace plasmalangswitch;

internal class DBus
{
    internal static void SwitchToNextLayout()
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Switch keyboard layout...");

        try
        {
            var userId = DetectUserId();

            var dbusProc = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "sudo",
                    Arguments = $"-u #{userId} DBUS_SESSION_BUS_ADDRESS=unix:path=/run/user/{userId}/bus qdbus org.kde.keyboard /Layouts org.kde.KeyboardLayouts.switchToNextLayout",
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            dbusProc.Start();
            dbusProc.WaitForExit();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"D-Bus send err: {ex.Message}");
        }
    }

    private static string DetectUserId()
    {
        var processes = Process.GetProcessesByName("kwin_wayland");
        if (processes.Length == 0)
        {
            processes = Process.GetProcessesByName("plasmashell");
        }

        if (processes.Length > 0)
        {
            var psProc = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "ps",
                    Arguments = $"-o uid= -p {processes[0].Id}",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };
            psProc.Start();
            string uidOutput = psProc.StandardOutput.ReadToEnd().Trim();
            psProc.WaitForExit();

            if (!string.IsNullOrEmpty(uidOutput))
            {
                return uidOutput;
            }
        }

        return "1000";
    }
}