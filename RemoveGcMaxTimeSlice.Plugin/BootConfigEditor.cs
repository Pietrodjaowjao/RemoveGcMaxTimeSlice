// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Pietro

using System.Text;
using System.Text.RegularExpressions;

namespace RemoveGcMaxTimeSlice.Plugin;

internal static class BootConfigEditor
{
    private static readonly Regex GcMaxTimeSliceLine = new(
        @"^[\t ]*gc-max-time-slice[\t ]*=.*(?:\r\n|\n|\r|$)",
        RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.CultureInvariant);

    public static bool Remove(string path)
    {
        if (!File.Exists(path))
            return false;

        var encoding = DetectEncoding(path);
        var original = File.ReadAllText(path, encoding);
        var updated = GcMaxTimeSliceLine.Replace(original, string.Empty);
        if (updated == original)
            return false;

        var temporaryPath = path + ".remove-gc-max-time-slice.tmp";
        try
        {
            File.WriteAllText(temporaryPath, updated, encoding);
            File.Move(temporaryPath, path, true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }

        return true;
    }

    private static Encoding DetectEncoding(string path)
    {
        Span<byte> prefix = stackalloc byte[3];
        using var stream = File.OpenRead(path);
        var count = stream.Read(prefix);

        if (count >= 3 && prefix[0] == 0xef && prefix[1] == 0xbb && prefix[2] == 0xbf)
            return new UTF8Encoding(true);
        if (count >= 2 && prefix[0] == 0xff && prefix[1] == 0xfe)
            return Encoding.Unicode;
        if (count >= 2 && prefix[0] == 0xfe && prefix[1] == 0xff)
            return Encoding.BigEndianUnicode;

        return new UTF8Encoding(false);
    }
}
