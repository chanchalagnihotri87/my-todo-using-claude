using MyTodo.Domain.Shared.Enums;

namespace MyTodo.Helpers
{
    public static class ObjectiveStatusDisplay
    {
        public static string GetBadgeClass(ObjectiveStatus status) => status switch
        {
            ObjectiveStatus.NotStarted => "bg-secondary-subtle text-secondary-emphasis border border-secondary-subtle",
            ObjectiveStatus.InProgress => "bg-warning-subtle text-warning-emphasis border border-warning-subtle",
            ObjectiveStatus.Completed => "bg-success-subtle text-success-emphasis border border-success-subtle",
            _ => "bg-secondary-subtle text-secondary-emphasis border border-secondary-subtle"
        };

        public static string GetText(ObjectiveStatus status) => status switch
        {
            ObjectiveStatus.NotStarted => "Not Started",
            ObjectiveStatus.InProgress => "In Progress",
            ObjectiveStatus.Completed => "Completed",
            _ => status.ToString()
        };
    }
}
