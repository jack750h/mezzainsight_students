using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebFrontEnd.Utilities
{
    public interface ITimeZoneDateTimeProvider
    {
        DateTime NowInAtlantic();
    }

    public class AtlanticDateTimeProvider : ITimeZoneDateTimeProvider
    {
        public DateTime NowInAtlantic()
        {
            var zone = TimeZoneInfo.FindSystemTimeZoneById("Atlantic Standard Time");
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zone);
        }
    }
}
