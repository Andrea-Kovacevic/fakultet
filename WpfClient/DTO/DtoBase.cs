using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WpfClient.DTO;

public abstract class DtoBase : INotifyPropertyChanged, IDataErrorInfo
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(name);
        OnPropertyChanged(nameof(IsValid));
        return true;
    }

    protected abstract string? Validate(string propertyName);

    protected abstract IEnumerable<string> ValidatedProperties { get; }

    public string Error => "";
    public string this[string columnName] => Validate(columnName) ?? "";
    public bool IsValid => ValidatedProperties.All(p => Validate(p) == null);

    protected static string? Required(string? value, string label)
    {
        if (string.IsNullOrWhiteSpace(value)) return $"{label} je obavezno polje.";
        if (value.Contains('|')) return $"{label} ne sme sadržati znak '|'.";
        return null;
    }

    protected static string? ValidateInt(string? value, string label, int min, int max)
    {
        if (!int.TryParse(value?.Trim(), out int v)) return $"{label} mora biti ceo broj.";
        if (v < min || v > max) return $"{label} mora biti između {min} i {max}.";
        return null;
    }
}
