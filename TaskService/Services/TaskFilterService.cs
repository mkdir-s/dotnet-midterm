using TaskService.Models;

namespace TaskService.Services;

public sealed record TaskFilterResult(
    IReadOnlyList<BugReportTask> HighSeverityOpenBugs,
    double TotalEstimatedHoursForOpenFeatures);

public static class TaskFilterService
{
    public static TaskFilterResult Filter(IEnumerable<BaseTask> tasks)
    {
        var highSeverityOpenBugs = tasks
            .Where(task => task is BugReportTask { IsCompleted: false, SeverityLevel: SeverityLevel.High })
            .Cast<BugReportTask>()
            .OrderByDescending(bug => bug.CreatedAt)
            .ToList();

        var totalEstimatedHours = tasks
            .Where(task => task is FeatureRequestTask { IsCompleted: false })
            .Sum(task => task is FeatureRequestTask feature ? feature.EstimatedHours : 0);

        return new TaskFilterResult(highSeverityOpenBugs, totalEstimatedHours);
    }
}
