namespace TaskService.Models;

public sealed class FeatureRequestTask : BaseTask
{
    public double EstimatedHours { get; private set; }

    public FeatureRequestTask(string title, double estimatedHours) : base(title)
    {
        EstimatedHours = estimatedHours;
    }
}
