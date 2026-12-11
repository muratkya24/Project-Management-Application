using System;

namespace ProjePilot
{
    /// <summary>
    /// MySQL bağlantı bilgisi. Şifre koda yazılmaz, PROJEPILOT_DB_PASSWORD ortam değişkeninden okunur.
    /// İsteğe bağlı: PROJEPILOT_DB_SERVER (varsayılan localhost), PROJEPILOT_DB_NAME (vtys), PROJEPILOT_DB_USER (root).
    /// </summary>
    internal static class Db
    {
        public static string ConnectionString =>
            $"Server={Env("PROJEPILOT_DB_SERVER", "localhost")};" +
            $"Database={Env("PROJEPILOT_DB_NAME", "vtys")};" +
            $"Uid={Env("PROJEPILOT_DB_USER", "root")};" +
            $"Pwd={Env("PROJEPILOT_DB_PASSWORD", "")};";

        private static string Env(string name, string fallback)
        {
            var value = Environment.GetEnvironmentVariable(name);
            return string.IsNullOrEmpty(value) ? fallback : value;
        }
    }
}
