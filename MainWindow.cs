using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using TaskManager.Controls;

namespace TaskManager;

public sealed class MainWindow : Window
{
    private readonly TaskBoard board = new();
    private readonly TextBox taskInput = new()
    {
        Watermark = "Назва нового завдання",
        VerticalContentAlignment = VerticalAlignment.Center
    };
    private readonly ListBox taskList = new();
    private readonly TextBlock remaining = new()
    {
        Foreground = new SolidColorBrush(Color.Parse("#46566A")),
        VerticalAlignment = VerticalAlignment.Center
    };
    private readonly TextBlock errorMessage = new()
    {
        Foreground = new SolidColorBrush(Color.Parse("#A12622")),
        MinHeight = 20,
        TextWrapping = TextWrapping.Wrap
    };

    public MainWindow()
    {
        Title = "Менеджер завдань";
        Width = 820;
        Height = 465;
        MinWidth = 620;
        MinHeight = 360;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Background = new SolidColorBrush(Color.Parse("#F1F5F9"));

        var header = new TextBlock
        {
            Text = "Менеджер завдань",
            FontSize = 26,
            FontWeight = FontWeight.Bold,
            Margin = new Thickness(0, 0, 0, 18)
        };
        var addButton = new Button
        {
            Content = "Додати",
            Background = new SolidColorBrush(Color.Parse("#175A91")),
            Foreground = Brushes.White,
            Padding = new Thickness(18, 8),
            Margin = new Thickness(10, 0, 0, 0)
        };

        var form = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        form.Children.Add(taskInput);
        Grid.SetColumn(addButton, 1);
        form.Children.Add(addButton);

        taskList.ItemsSource = board.Tasks;
        taskList.Background = Brushes.Transparent;
        taskList.Styles.Add(new Style(selector => selector.OfType<ListBoxItem>())
        {
            Setters = { new Setter(ContentControl.HorizontalContentAlignmentProperty, HorizontalAlignment.Stretch) }
        });
        taskList.ItemTemplate = new FuncDataTemplate<TaskItem>((task, _) =>
            task is null ? null : CreateTaskRow(task));
        var listPanel = new Border
        {
            Background = Brushes.White,
            BorderBrush = new SolidColorBrush(Color.Parse("#CBD5E1")),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(4),
            Child = taskList
        };

        remaining.Margin = new Thickness(0, 14, 0, 0);

        var page = new Grid
        {
            Margin = new Thickness(24),
            RowDefinitions = new RowDefinitions("Auto,Auto,Auto,*,Auto")
        };
        page.Children.Add(header);
        Grid.SetRow(form, 1);
        page.Children.Add(form);
        errorMessage.Margin = new Thickness(0, 5, 0, 5);
        Grid.SetRow(errorMessage, 2);
        page.Children.Add(errorMessage);
        Grid.SetRow(listPanel, 3);
        page.Children.Add(listPanel);
        Grid.SetRow(remaining, 4);
        page.Children.Add(remaining);
        Content = page;

        addButton.Click += OnAddClick;
        taskInput.KeyDown += OnInputKeyDown;
        Opened += (_, _) => taskInput.Focus();
        UpdateRemaining();
    }

    private TaskItemControl CreateTaskRow(TaskItem task)
    {
        var row = new TaskItemControl { TaskTitle = task.Title };
        row.Bind(TaskItemControl.IsCompletedProperty, new Binding(nameof(TaskItem.IsCompleted))
        {
            Source = task,
            Mode = BindingMode.OneWay
        });

        row.CompletionChanged += completed =>
        {
            board.SetCompleted(task, completed);
            errorMessage.Text = "";
            UpdateRemaining();
        };
        row.DeleteRequested += () =>
        {
            board.Remove(task);
            errorMessage.Text = "";
            UpdateRemaining();
        };

        return row;
    }

    private void OnAddClick(object? sender, RoutedEventArgs e) => AddTask();

    private void OnInputKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            AddTask();
            e.Handled = true;
        }
    }

    private void AddTask()
    {
        try
        {
            var task = board.Add(taskInput.Text);
            taskList.ScrollIntoView(task);
            taskInput.Clear();
            errorMessage.Text = "";
            UpdateRemaining();
        }
        catch (ArgumentException exception)
        {
            errorMessage.Text = exception.Message;
        }

        taskInput.Focus();
    }

    private void UpdateRemaining() => remaining.Text = $"Невиконані завдання: {board.Remaining}";
}
