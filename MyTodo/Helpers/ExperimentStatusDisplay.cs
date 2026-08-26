using MyTodo.Domain.Shared.Enums;

namespace MyTodo.Helpers
{
    public static class ExperimentStatusDisplay
    {
        public static string GetBadgeClass(ExperimentStatus status) => status switch
        {
            ExperimentStatus.Innovation => "bg-secondary-subtle text-secondary-emphasis border border-secondary-subtle",
            ExperimentStatus.Verifying => "bg-warning-subtle text-warning-emphasis border border-warning-subtle",
            ExperimentStatus.Verified => "bg-info-subtle text-info-emphasis border border-info-subtle",
            ExperimentStatus.AddedInSOP => "bg-success-subtle text-success-emphasis border border-success-subtle",
            ExperimentStatus.Discarded => "bg-danger-subtle text-danger-emphasis border border-danger-subtle",
            _ => "bg-secondary-subtle text-secondary-emphasis border border-secondary-subtle"
        };

        public static string GetText(ExperimentStatus status) => status switch
        {
            ExperimentStatus.Innovation => "Innovation",
            ExperimentStatus.Verifying => "Verifying",
            ExperimentStatus.Verified => "Verified",
            ExperimentStatus.AddedInSOP => "Added In SOP",
            ExperimentStatus.Discarded => "Discarded",
            _ => status.ToString()
        };
    }
}
