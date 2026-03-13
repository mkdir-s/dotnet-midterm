namespace TaskService.Models;

public abstract class BaseTask
{
    public delegate void TaskCompletedHandler(BaseTask task);

    public event TaskCompletedHandler? OnTaskCompleted;

    public Guid Id { get; }
    public string Title { get; private set; }
    public DateTime CreatedAt { get; }
    public bool IsCompleted { get; private set; }

    protected BaseTask(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title is required.", nameof(title));
        }

        Id = Guid.NewGuid();
        Title = title.Trim();
        CreatedAt = DateTime.UtcNow;
        IsCompleted = false;
    }

    public bool CompleteTask()
    {
        if (IsCompleted)
        {
            return false;
        }

        IsCompleted = true;
        OnTaskCompleted?.Invoke(this);
        return true;
    }
}
