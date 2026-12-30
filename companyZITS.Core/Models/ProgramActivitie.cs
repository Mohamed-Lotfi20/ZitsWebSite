using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class ProgramActivitie
    {
        public int Id { get; set; }
        public int ProgramId { get; set; }
        public string? Name_Ar { get; set; }
        public string? Name_En { get; set; }
        public string? PhotoURL { get; set; }
        public string? PhotoTitle { get; set; }
        public string? PhotoDiscription { get; set; }
        public Nullable<System.DateTime> InsertedDate { get; set; }
        public int? InsertedUserId { get; set; }
        public Nullable<int> LastModifiedUserId { get; set; }
        public Nullable<System.DateTime> LastModifiedDate { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
        [JsonIgnore]
        public virtual OurProgram? OurProgram { get; set; }
        [JsonIgnore]
        public virtual User? User { get; set; }

    }
}
