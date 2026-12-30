using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public partial class HomeSetting
    {
        public int Id { get; set; }
        public string? LPTitle_Ar { get; set; }
        public string? LPTitle_En { get; set; }
        public string? LPSubTitle_Ar { get; set; }
        public string? LPSubTitle_En { get; set; }
        public string? LPImagePath { get; set; }
        public string? LPImageTitle { get; set; }
        public string? LPImageDiscription { get; set; }
        public Nullable<bool> ShowRecentlyArrived { get; set; }
        public Nullable<bool> ShowTodayOffer { get; set; }
        public Nullable<bool> ShowBestSeller { get; set; }
        public Nullable<bool> ShowOurProgrammesInHome { get; set; }
        public Nullable<int> DefaultProgrammId { get; set; }
        public Nullable<bool> ShowHowWeWorkInHome { get; set; }
        public string? HWWSliderImagePath { get; set; }
        public string? HWWSliderImageTitle { get; set; }
        public string? HWWSliderImageDiscription { get; set; }
        public Nullable<bool> ShowArticlesInHome { get; set; }
        public Nullable<int> HomeArticlesCount { get; set; }
        public Nullable<bool> ShowClientsInHome { get; set; }
        public Nullable<int> HomeClientsCount { get; set; }
        public string? CSTitle_Ar { get; set; }
        public string? CSTitle_En { get; set; }
        public string? CSSubTitle_Ar { get; set; }
        public string? CSSubTitle_En { get; set; }
        public Nullable<bool> ShowClientsReviews { get; set; }
        public string? RSTitle_Ar { get; set; }
        public string? RSTitle_En { get; set; }
        public string? RSSubTitle_Ar { get; set; }
        public string? RSSubTitle_En { get; set; }
        public string? FSTitle_Ar { get; set; }
        public string? FSTitle_En { get; set; }
        public string? FSSubTitle_Ar { get; set; }
        public string? FSSubTitle_En { get; set; }
        public string? TwiterLink { get; set; }
        public string? LinkedInLink { get; set; }
        public string? FacebookLink { get; set; }
        public string? GithubLink { get; set; }
        public string? TiktokLink { get; set; }
        public string? InstgramLink { get; set; }
        public string? WhatsappLink { get; set; }
        public string? YoutubeLink { get; set; }
        public string? Address { get; set; }
        public string? Address_En { get; set; }
        public string? OurNumbers { get; set; }
        public string? KeyCode { get; set; }
        public string? LName_Ar { get; set; }
        public string? LName_En { get; set; }
        public string? LSubName_Ar { get; set; }
        public string? LSubName_En { get; set; }
        public Nullable<System.DateTime> InsertedDate { get; set; }
        public int InsertedUserId { get; set; }
        public Nullable<int> LastModifiedUserId { get; set; }
        public Nullable<System.DateTime> LastModifiedDate { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
        [JsonIgnore]
        public virtual User User { get; set; }

    }
}
