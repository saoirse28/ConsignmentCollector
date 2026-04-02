using System.Globalization;
using ConsignmentCollector.Domain.Enums;

namespace ConsignmentCollector.App.Converters;

/// <summary>
/// Converts sync state to a human-readable icon string.
/// </summary>
public sealed class SyncStateIconConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        // Also used as "bool visibility" for Category field
        if (value is string s)
            return !string.IsNullOrWhiteSpace(s);

        if (value is SyncState state)
        {
            return state switch
            {
                SyncState.Synced => "☁️ synced",
                SyncState.Created => "⬆ new",
                SyncState.Updated => "⬆ modified",
                SyncState.Deleted => "🗑 deleted",
                _ => ""
            };
        }

        return false;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
