using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class ProgramActivitiesView
    {
        public int Id { get; set; }
        public Nullable<long> RowNo { get; set; }
        public int ProgramId { get; set; }
        public string? ProgramActivity_Ar { get; set; }
        public string? ProgramActivity_En { get; set; }
        public string? Description1 { get; set; }
        public string? Description2 { get; set; }
        public string? Name_Ar { get; set; }
        public string? Name_En { get; set; }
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
