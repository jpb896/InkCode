using System;
using System.IO;

namespace InkCode;

public static class StyleSettings
{
    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "InkCode", "ribbon-style.txt");

    public static event Action? Changed;

    public static bool UseRefreshedRibbon { get; private set; } = Load();

    public static void Set(bool value)
    {
        if (value == UseRefreshedRibbon) return;
        UseRefreshedRibbon = value;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, value ? "refresh" : "standard");
        }
        catch { /* non-fatal: setting just won't persist */ }
        Changed?.Invoke();
    }

    private static bool Load()
    {
        try { return File.Exists(FilePath) && File.ReadAllText(FilePath).Trim() == "refresh"; }
        catch { return false; }
    }
}