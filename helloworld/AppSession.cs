using System.Collections.Generic;

namespace helloworld
{
    public static class AppSession
    {
        public static string ConnectionStringOverride { get; set; }
        public static string CurrentLogin { get; set; }
        public static HashSet<string> CurrentRoles { get; } = new HashSet<string>();

        public static bool IsInRole(string role) => !string.IsNullOrEmpty(role) && CurrentRoles.Contains(role);

        public static void Clear()
        {
            ConnectionStringOverride = null;
            CurrentLogin = null;
            CurrentRoles.Clear();
        }
    }
}


