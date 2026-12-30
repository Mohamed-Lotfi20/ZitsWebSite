namespace companyZITS.Core.SearchModels
{
    public class PackageDetailsSM
    {
        public int? Id { get; set; }
        public string? PackageName_Ar { get; set; }
        public string? PackageName_En { get; set; }
        public string? ProductName_Ar { get; set; }
        public string? ProductName_En { get; set; }
        public int? PackageId { get; set; }
    }

    public class PackageDetailsHomeSM
    {
        public int PackageId { get; set; }
    }
}
