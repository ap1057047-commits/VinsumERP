public static class LocationValidationHelper
{
    /// <summary>
    /// Checks if a string contains three or more consecutive identical characters (e.g., "aaa", "   ").
    /// </summary>
    public static bool IsOK(string s)
    {
        if (s.Length < 3) return true;

        for (int i = 2; i < s.Length; i++)
        {
            if (s[i] == s[i - 1] && s[i] == s[i - 2])
            {
                return false;
            }
        }
        return true;
    }
}