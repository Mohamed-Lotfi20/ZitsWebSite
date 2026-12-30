namespace companyZITS.Api.Dtos
{
    public class PackageMainDTO : PackageMainPutDTO
    {
        public Base64Dto? ImageURL { get; set; }
    }
    public class PackageMainPutDTO
    {
        public string Name_Ar { get; set; }
        public string? Name_En { get; set; }
        public string Description_Ar { get; set; }
        public string? Description_En { get; set; }
        public decimal? Discount { get; set; }
        public bool IsValid { get; set; }
    }
}
