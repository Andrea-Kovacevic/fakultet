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

    public static readonly RoutedUICommand OpenPosetioci = new(
    "Posetioci", nameof(OpenPosetioci), typeof(AppCommands),
    new InputGestureCollection { new KeyGesture(Key.D1, ModifierKeys.Control) });

    public static readonly RoutedUICommand OpenKnjige = new(
        "Knjige", nameof(OpenKnjige), typeof(AppCommands),
        new InputGestureCollection { new KeyGesture(Key.D2, ModifierKeys.Control) });

    public static readonly RoutedUICommand OpenAutori = new(
        "Autori", nameof(OpenAutori), typeof(AppCommands),
        new InputGestureCollection { new KeyGesture(Key.D3, ModifierKeys.Control) });

    public static readonly RoutedUICommand OpenIzdavaci = new(
        "Izdavači", nameof(OpenIzdavaci), typeof(AppCommands),
        new InputGestureCollection { new KeyGesture(Key.D4, ModifierKeys.Control) });
}