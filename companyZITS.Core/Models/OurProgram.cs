
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class OurProgram
    {
        public OurProgram()
        {
            this.ProgramActivities = new HashSet<ProgramActivitie>();
            this.ProgramFeatures = new HashSet<ProgramFeature>();
            this.ProgramPhotos = new HashSet<ProgramPhoto>();
            this.DemoRequests = new HashSet<DemoRequest>();
        }

        public int Id { get; set; }
        public Nullable<int> ProgramId { get; set; }
        public string Name_Ar { get; set; }
        public string Name_En { get; set; }
        public string Description1 { get; set; }
        public string Description2 { get; set; }
        public string? PhotoURL { get; set; }
        public string? PhotoTitle { get; set; }
        public string? PhotoDiscription { get; set; }
        public string? DownloadLink { get; set; }
        public Nullable<System.DateTime> InsertedDate { get; set; }
        public int InsertedUserId { get; set; }
        public Nullable<int> LastModifiedUserId { get; set; }
        public Nullable<System.DateTime> LastModifiedDate { get; set; }
        public Nullable<bool> IsInTop { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
        [JsonIgnore]
        public virtual User User { get; set; }
        [JsonIgnore]
        public virtual ICollection<ProgramActivitie> ProgramActivities { get; set; }
        [JsonIgnore]
        public virtual ICollection<ProgramFeature> ProgramFeatures { get; set; }
        [JsonIgnore]
        public virtual ICollection<ProgramPhoto> ProgramPhotos { get; set; }
        [JsonIgnore]
        public virtual ICollection<DemoRequest> DemoRequests { get; set; }
    }
}
