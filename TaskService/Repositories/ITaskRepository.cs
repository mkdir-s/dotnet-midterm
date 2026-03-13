using TaskService.Models;

namespace TaskService.Repositories;

public interface ITaskRepository
{
    IReadOnlyList<BaseTask> GetAll();
    BaseTask? GetById(Guid id);
    BugReportTask AddBugReport(string title, SeverityLevel severityLevel);
    FeatureRequestTask AddFeatureRequest(string title, double estimatedHours);
    bool Complete(Guid id);
}
