using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class CategoriesView
    {
        public int Id { get; set; }
        public Nullable<long> RowNo { get; set; }
        public string Name_Ar { get; set; }
        public string Name_EN { get; set; }
        public string? PhotoURL { get; set; }
        public string? PhotoTitle { get; set; }
        public string? PhotoDiscription { get; set; }
        public Nullable<bool> IsInTop5 { get; set; }
        public Nullable<System.DateTime> InsertedDate { get; set; }
        public int InsertedUserId { get; set; }
        public string? InsertedUserName { get; set; }

        public Nullable<int> LastModifiedUserId { get; set; }
        public string? LastModifiedUserName { get; set; }

        public Nullable<System.DateTime> LastModifiedDate { get; set; }
    }
}
