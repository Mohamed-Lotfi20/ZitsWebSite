namespace companyZITS.Api.Dtos
{
    public class LandSectionPhotoDTO
    {
        public int Id { get; set; }
        public string? Title_Ar { get; set; }
        public string? Title_En { get; set; }
        public string? SubTitle_Ar { get; set; }
        public string? SubTitle_En { get; set; }
        public string? Base64String { get; set; }
    }
    public class putLandSectionPhotoDTO
    {
    
        public string? Base64String { get; set; }
    }
}
