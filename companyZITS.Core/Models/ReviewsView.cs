using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class ReviewsView
    {
        public int Id { get; set; }
        public Nullable<long> RowNo { get; set; }
        public string ClientName { get; set; }
        public string ClientAddress { get; set; }
        public string ActivityType { get; set; }
        public string SoftwareName { get; set; }
        public string? PhotoURL { get; set; }
        public string? PhotoTitle { get; set; }
        public string? PhotoDiscription { get; set; }
        public Nullable<System.DateTime> InsertDate { get; set; }
        public int InsertedUserId { get; set; }
        public Nullable<int> LastModifiedUserId { get; set; }
        public Nullable<System.DateTime> LastModifiedDate { get; set; }
    }
}
