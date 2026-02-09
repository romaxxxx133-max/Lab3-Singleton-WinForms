using System;
using System.IO;

namespace SingletonLib
{
    public sealed class Logger
    {
        private static readonly Lazy<Logger> _instance =
            new Lazy<Logger>(() => new Logger());

        public static Logger Instance => _instance.Value;

        private readonly string _logPath;
        private readonly object _lock = new object();

        private Logger()
        {
            var folder = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "logs");

            Directory.CreateDirectory(folder);
            _logPath = Path.Combine(folder, "app.log");
        }

        public void Log(string message)
        {
            var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
            lock (_lock)
            {
                File.AppendAllText(_logPath, line + Environment.NewLine);
            }
        }
    }
}
