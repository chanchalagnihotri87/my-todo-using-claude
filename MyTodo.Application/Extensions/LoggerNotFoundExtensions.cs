using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Logging;

namespace MyTodo.Application.Extensions
{
    public static class LoggerNotFoundExtensions
    {
        public static bool LogIfNotFound<T>(this ILogger logger, [NotNullWhen(false)] T? entity, string entityName, object id, string context) where T : class
        {
            if (entity is null)
            {
                logger.LogWarning("{EntityName} {Id} not found {Context}", entityName, id, context);
                return true;
            }
            return false;
        }
    }
}
