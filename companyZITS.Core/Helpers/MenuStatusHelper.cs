using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Helpers
{
    public static class MenuStatusHelper
    {
        public static int GetStatusOpen(TimeSpan? fromTime, TimeSpan? toTime, bool? isOpen)
        {
            var now = DateTime.Now.GetLocalDateTime();
            if (isOpen == false)
                return 0;

            if (fromTime == null || toTime == null)
                return 1;

            DateTime fromDateTime;
            DateTime toDateTime;

            if (fromTime <= toTime)
            {
                fromDateTime = now.Date.Add(fromTime.Value);
                toDateTime = now.Date.Add(toTime.Value);
            }
            else
            {
                fromDateTime = now.Date.Add(fromTime.Value);
                toDateTime = now.Date.AddDays(1).Add(toTime.Value);

                if (now.TimeOfDay < toTime.Value)
                    fromDateTime = fromDateTime.AddDays(-1);
            }

            return (now >= fromDateTime && now < toDateTime) ? 1 : 0;
        }
    }
}
