using TaskService.Models;

namespace TaskService.Repositories;

public sealed class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<BaseTask> _tasks = new();
    private readonly object _lock = new();

    public InMemoryTaskRepository()
    {
        _tasks.Add(new BugReportTask("Login page crashes", SeverityLevel.High));
        _tasks.Add(new FeatureRequestTask("Add export to CSV", 8));
        _tasks.Add(new BugReportTask("Misspelled label", SeverityLevel.Low));
    }

    public IReadOnlyList<BaseTask> GetAll()
    {
        lock (_lock)
        {
            return _tasks.ToList();
        }
    }

    public BaseTask? GetById(Guid id)
    {
        lock (_lock)
        {
            return _tasks.FirstOrDefault(task => task.Id == id);
        }
    }

    public BugReportTask AddBugReport(string title, SeverityLevel severityLevel)
    {
        var task = new BugReportTask(title, severityLevel);

        lock (_lock)
        {
            _tasks.Add(task);
        }

        return task;
    }

    public FeatureRequestTask AddFeatureRequest(string title, double estimatedHours)
    {
        var task = new FeatureRequestTask(title, estimatedHours);

        lock (_lock)
        {
            _tasks.Add(task);
        }

        return task;
    }

    public bool Complete(Guid id)
    {
        lock (_lock)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            return task?.CompleteTask() ?? false;
        }
    }
}
