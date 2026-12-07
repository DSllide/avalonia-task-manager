using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace TaskManager.Controls;

public sealed partial class TaskStatusBadge : UserControl
{
    public static readonly StyledProperty<bool> IsCompletedProperty =
        AvaloniaProperty.Register<TaskStatusBadge, bool>(nameof(IsCompleted));

    public TaskStatusBadge() => AvaloniaXamlLoader.Load(this);

    public bool IsCompleted
    {
        get => GetValue(IsCompletedProperty);
        set => SetValue(IsCompletedProperty, value);
    }
}
