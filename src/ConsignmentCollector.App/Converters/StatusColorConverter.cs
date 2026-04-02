using System.Globalization;

namespace ConsignmentCollector.App.Converters;

/// <summary>
/// Converts <see cref="Domain.Enums.ItemStatus"/> to a color for display.
/// </summary>
public sealed class StatusColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        // Also used as a "non-null/non-empty bool" converter for IsVisible
        if (value is Domain.Enums.ItemStatus status)
        {
            return status switch
            {
                Domain.Enums.ItemStatus.Draft => "#9e9e9e",
                Domain.Enums.ItemStatus.Listed => "#1976d2",
                Domain.Enums.ItemStatus.Active => "#388e3c",
                Domain.Enums.ItemStatus.Sold => "#f57c00",
                Domain.Enums.ItemStatus.Returned => "#7b1fa2",
                Domain.Enums.ItemStatus.Expired => "#d32f2f",
                _ => "#757575"
            };
        }

        // Null/empty check mode
        return value switch
        {
            null => false,
            string s => !string.IsNullOrWhiteSpace(s),
            decimal d => d > 0,
            _ => true
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
