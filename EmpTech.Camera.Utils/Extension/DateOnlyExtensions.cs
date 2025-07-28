namespace EmpTech.Camera.Utils.Extension
{
    public static class DateOnlyExtensions
    {
        public static DateTime ToDateTime(this DateOnly dateOnly, TimeOnly? timeOnly = null)
        {
            var time = timeOnly ?? TimeOnly.MinValue;
            return new DateTime(dateOnly.Year, dateOnly.Month, dateOnly.Day, time.Hour, time.Minute, time.Second);
        }

        public static DateOnly ToDateOnly(this DateTime dateTime)
        {
            return new DateOnly(dateTime.Year, dateTime.Month, dateTime.Day);
        }
    }
}
