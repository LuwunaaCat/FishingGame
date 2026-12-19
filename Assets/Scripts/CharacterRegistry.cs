using System.Collections.Generic;

public static class CharacterRegistry
{
    static readonly HashSet<string> active = new();

    public static bool TryClaim(string guid)
    {
        if (string.IsNullOrEmpty(guid)) return false;

        return active.Add(guid);
    }

    public static void Release(string guid)
    {
        if (!string.IsNullOrEmpty(guid)) active.Remove(guid);
    }

    public static void Clear() => active.Clear();
}