using System.Windows.Input;

namespace WpfClient.Commands;

public static class AppCommands
{
    public static readonly RoutedUICommand Edit = new(
        "Edit", nameof(Edit), typeof(AppCommands),
        new InputGestureCollection { new KeyGesture(Key.E, ModifierKeys.Control) });

    public static readonly RoutedUICommand Delete = new(
        "Delete", nameof(Delete), typeof(AppCommands),
        new InputGestureCollection { new KeyGesture(Key.Delete) });
}