namespace companyZITS.Core.SearchModels
{
    public class ProductSM
    {
        public int? Id { get; set; }
        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }
        public int? StatusId { get; set; }
        public int? CountryId { get; set; }


    }
    public class lstProductSM
    {
        public int? Id { get; set; }
        public List<int>? BrandIds { get; set; } 
        public List<int>? CategoryIds { get; set; } 
        public int? StatusId { get; set; }
    }
}
