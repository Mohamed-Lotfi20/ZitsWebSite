namespace companyZITS.Api.Dtos
{
    public class PhotoDTO
    {
        public string Base64String { get; set; }
        public string? PhotoTitle { get; set; }
        public string? PhotoDiscription { get; set; }
   
    }

    public class AllowNullPhotoDTO
    {
        public string? Base64String { get; set; }
        public string? PhotoTitle { get; set; }
        public string? PhotoDiscription { get; set; }
    }
}
