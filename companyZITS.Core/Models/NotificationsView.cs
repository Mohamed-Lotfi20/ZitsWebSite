using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class NotificationsView
    {
        public int Id { get; set; }
        public Nullable<long> RowNo { get; set; }
        public Nullable<int> UserId { get; set; }
        public string? FullName { get; set; }
        public string? Title_Ar { get; set; }
        public string? Title_En { get; set; }
        public string? Description_Ar { get; set; }
        public string? Description_En { get; set; }
        public Nullable<System.DateTime> Date { get; set; }
        public string? Photo { get; set; }
        public Nullable<int> ScreenId { get; set; }
        public int? OrderId { get; set; }
        public string? Serial { get; set; }
        public string? OrderSerial { get; set; }
        public string? Name { get; set; }
        public string? JOString { get; set; }
        public Nullable<bool> IsReaded { get; set; }
    }
}
