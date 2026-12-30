using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class LandSectionPhoto
    {
        public int Id { get; set; }
        public string? Title_Ar { get; set; }
        public string? Title_En { get; set; }
        public string? SubTitle_Ar { get; set; }
        public string? SubTitle_En { get; set; }
        public string? PhotoUrl { get; set; }
        public Nullable<int> InsertedUserId { get; set; }
        public Nullable<int> LastModifiedUserId { get; set; }
        public Nullable<System.DateTime> LastModifiedDate { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
    }
}
