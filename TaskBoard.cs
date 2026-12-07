using System.Collections.ObjectModel;

namespace TaskManager;

internal sealed class TaskItem(string title)
{
    public string Title { get; } = title;
    public bool IsCompleted { get; internal set; }
}

internal sealed class TaskBoard
{
    private readonly ObservableCollection<TaskItem> tasks = [];

    public TaskBoard()
    {
        Tasks = new ReadOnlyObservableCollection<TaskItem>(tasks);
    }

    public ReadOnlyObservableCollection<TaskItem> Tasks { get; }
    public int Remaining => tasks.Count(task => !task.IsCompleted);

    public TaskItem Add(string? title)
    {
        title = title?.Trim();
        if (string.IsNullOrEmpty(title))
            throw new ArgumentException("Введіть назву завдання.");

        var task = new TaskItem(title);
        tasks.Add(task);
        return task;
    }

    public void SetCompleted(TaskItem task, bool completed)
    {
        task.IsCompleted = completed;
    }

    public void Remove(TaskItem task)
    {
        tasks.Remove(task);
    }
}
