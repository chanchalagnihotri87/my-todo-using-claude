using MyTodo.Domain.Shared.Enums;

namespace MyTodo.Helpers
{
    public static class SolutionStatusDisplay
    {
        public static string GetBadgeClass(SolutionStatus status) => status switch
        {
            SolutionStatus.Planned => "bg-secondary-subtle text-secondary-emphasis border border-secondary-subtle",
            SolutionStatus.Verifying => "bg-warning-subtle text-warning-emphasis border border-warning-subtle",
            SolutionStatus.Verified => "bg-info-subtle text-info-emphasis border border-info-subtle",
            SolutionStatus.AddedInRoutine => "bg-primary-subtle text-primary-emphasis border border-primary-subtle",
            SolutionStatus.BecomeSecondNature => "bg-success-subtle text-success-emphasis border border-success-subtle",
            SolutionStatus.Discarded => "bg-danger-subtle text-danger-emphasis border border-danger-subtle",
            _ => "bg-secondary-subtle text-secondary-emphasis border border-secondary-subtle"
        };

        public static string GetText(SolutionStatus status) => status switch
        {
            SolutionStatus.Planned => "Planned",
            SolutionStatus.Verifying => "Verifying",
            SolutionStatus.Verified => "Verified",
            SolutionStatus.AddedInRoutine => "Added in Routine",
            SolutionStatus.BecomeSecondNature => "Become Second Nature",
            SolutionStatus.Discarded => "Discarded",
            _ => status.ToString()
        };
    }
}
