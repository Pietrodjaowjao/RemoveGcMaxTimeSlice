// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Pietro

using BepInEx;
using BepInEx.Unity.IL2CPP;

namespace RemoveGcMaxTimeSlice.Plugin;

[BepInPlugin(Guid, Name, Version)]
[BepInProcess("Among Us.exe")]
public sealed class BootConfigPlugin : BasePlugin
{
    public const string Guid = "dev.pietro420.removegcmaxtimeslice";
    public const string Name = "Remove GC Max Time Slice";
    public const string Version = "1.0.0";

    public override void Load()
    {
        var path = Path.Combine(Paths.GameDataPath, "boot.config");
        try
        {
            if (!BootConfigEditor.Remove(path))
            {
                return;
            }

            Log.LogWarning("Removed gc-max-time-slice from boot.config. Closing the game so Unity can use the change on the next launch.");
            Environment.Exit(0);
        }
        catch (Exception exception)
        {
            Log.LogError($"Could not update {path}; the game will remain open. {exception}");
        }
    }
}
