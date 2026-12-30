using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class ArticleView
    {
        public int Id { get; set; }
        public Nullable<long> RowNo { get; set; }
        public string? Title_Ar { get; set; }
        public string? Title_En { get; set; }
        public string? Discription_Ar { get; set; }
        public string? Discription_En { get; set; }
        public Nullable<System.DateTime> CreationDate { get; set; }
        public string Creator { get; set; }
        public Nullable<int> ViewsCount { get; set; }
        public Nullable<bool> IsInTop { get; set; }
        public Nullable<bool> IsArabic { get; set; }
        public string? PhotoURL { get; set; }
        public string? PhotoTitle { get; set; }
        public string? PhotoDiscription { get; set; }
        public Nullable<System.DateTime> InsertedDate { get; set; }
        public int InsertedUserId { get; set; }
        public string? InsertedUserName { get; set; }

        public Nullable<int> LastModifiedUserId { get; set; }
        public string? LastModifiedUserName { get; set; }

        public Nullable<System.DateTime> LastModifiedDate { get; set; }
    }
}
