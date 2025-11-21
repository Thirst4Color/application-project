using System;

namespace MosaicIS.Core.Common
{
    public static class Logger
    {
        public static void LogInfo(string message)
        {
            // В реальном проекте здесь будет запись в файл или БД
            System.Diagnostics.Debug.WriteLine($"[INFO] {DateTime.Now:yyyy-MM-dd HH:mm:ss}: {message}");
        }

        public static void LogError(string message, Exception ex = null)
        {
            string errorMessage = $"[ERROR] {DateTime.Now:yyyy-MM-dd HH:mm:ss}: {message}";
            if (ex != null)
            {
                errorMessage += $"\nException: {ex.Message}\nStackTrace: {ex.StackTrace}";
            }
            System.Diagnostics.Debug.WriteLine(errorMessage);
        }

        public static void LogWarning(string message)
        {
            System.Diagnostics.Debug.WriteLine($"[WARNING] {DateTime.Now:yyyy-MM-dd HH:mm:ss}: {message}");
        }
    }
}