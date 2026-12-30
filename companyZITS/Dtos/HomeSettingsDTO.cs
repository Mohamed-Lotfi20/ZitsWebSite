namespace companyZITS.Api.Dtos
{
    public class HomeSettingsDTO
    {
        public int Id { get; set; }
        public string? LPTitle_Ar { get; set; } // Main Title Ar
        public string? LPTitle_En { get; set; } // Main Title En
        public string? LPSubTitle_Ar { get; set; } // Sub Title Ar
        public string? LPSubTitle_En { get; set; }// Sub Title En
        public Nullable<bool> ShowRecentlyArrived { get; set; }
        public Nullable<bool> ShowTodayOffer { get; set; }
        public Nullable<bool> ShowBestSeller { get; set; }
        public Nullable<bool> ShowOurProgrammesInHome { get; set; }
        public Nullable<int> DefaultProgrammId { get; set; }
        public Nullable<bool> ShowHowWeWorkInHome { get; set; }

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
        public PhotoDTO? LPImage { get; set; }
        public PhotoDTO? HWWSliderImage { get; set; }
        public string? LName_Ar { get; set; }
        public string? LName_En { get; set; }
        public string? LSubName_Ar { get; set; }
        public string? LSubName_En { get; set; }

    }
}
