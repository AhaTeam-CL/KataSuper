namespace Kata3.Launcher.Core.Tools;

public static class Minecraft
{
    public static List<string?> GetVersionList(string minecraftRoot)
    {
        string versionsDir = Path.Combine(minecraftRoot, "versions");
        if (Directory.Exists(versionsDir))
        {
            var versionNames = Directory.GetDirectories(versionsDir)
                .Select(Path.GetFileName)
                .ToList();
            // versionNames 即为所有已安装的版本名称
            return versionNames;
        }
        else
        {
            return new List<string>();
        }
    }
}