using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace TaskManager.Controls;

public sealed partial class TaskItemControl : UserControl
{
    public static readonly StyledProperty<string> TaskTitleProperty =
        AvaloniaProperty.Register<TaskItemControl, string>(nameof(TaskTitle), "");

    public static readonly StyledProperty<bool> IsCompletedProperty =
        AvaloniaProperty.Register<TaskItemControl, bool>(nameof(IsCompleted));

    public TaskItemControl() => AvaloniaXamlLoader.Load(this);

    public string TaskTitle
    {
        get => GetValue(TaskTitleProperty);
        set => SetValue(TaskTitleProperty, value);
    }

    public bool IsCompleted
    {
        get => GetValue(IsCompletedProperty);
        set => SetValue(IsCompletedProperty, value);
    }

    public event Action<bool>? CompletionChanged;
    public event Action? DeleteRequested;

    private void OnCompletionClick(object? sender, RoutedEventArgs e)
    {
        if (sender is CheckBox checkBox)
            CompletionChanged?.Invoke(checkBox.IsChecked == true);
    }

    private void OnDeleteClick(object? sender, RoutedEventArgs e) => DeleteRequested?.Invoke();
}
