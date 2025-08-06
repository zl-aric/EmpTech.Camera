namespace EmpTech.Camera.App.Converters;

public class ScaleConverter : IMultiValueConverter
{
    public object Convert(IList<object> values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Count >= 2 && 
            values[0] is double actualWidth && 
            values[1] is double designWidth)
        {
            return actualWidth / designWidth;
        }
        return 1.0;
    }
}