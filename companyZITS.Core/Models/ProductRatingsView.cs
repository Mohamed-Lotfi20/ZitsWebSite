using System;

namespace companyZITS.Core.Models
{
    public class ProductRatingsView
    {
        public int Id { get; set; }
        public Nullable<long> RowNo { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public Nullable<int> ProductId { get; set; }
        public string ProductsName_Ar { get; set; }
        public string ProductsName_En { get; set; }
        public Nullable<int> Rating { get; set; }
    }
}