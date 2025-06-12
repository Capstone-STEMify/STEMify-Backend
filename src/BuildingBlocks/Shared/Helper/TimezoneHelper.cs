using System.Runtime.InteropServices;

namespace Shared.Helper
{
    public static class TimezoneHelper
    {
        private static TimeZoneInfo GetVietnamTimeZone()
        {
            string timeZoneId = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
                ? "SE Asia Standard Time"
                : "Asia/Ho_Chi_Minh";
            return TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }

        public static DateTimeOffset GetCurrentVietnamTime()
        {
            try
            {
                var utcNow = DateTimeOffset.UtcNow;
                var vietnamTimeZone = GetVietnamTimeZone();
                return TimeZoneInfo.ConvertTime(utcNow, vietnamTimeZone);
            }
            catch (TimeZoneNotFoundException)
            {
                return DateTimeOffset.UtcNow;
            }
        }
    }
}
