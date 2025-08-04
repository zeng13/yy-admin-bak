using System.Runtime.CompilerServices;

namespace YY.Admin.Core
{
    public interface ILoggerService
    {
        void LogInformation(string message);
        void LogWarning(string message);
        void LogError(string message, Exception? ex = null);
        void LogDebug(string message);
        void LogPerformance(string operationName, TimeSpan duration);
    }
}
