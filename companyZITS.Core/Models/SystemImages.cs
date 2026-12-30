using System.ComponentModel.DataAnnotations.Schema;

namespace companyZITS.Core.Models
{
    [Table("SystemImages")]
    public class SystemImages
    {
        public int Id { get; set; }
        public string ItemName_ar { get; set; }
        public string ItemName_en { get; set; }
        public string? ItemCategoryName_ar { get; set; }
        public string? ItemCategoryName_en { get; set; }
        public string? ImagePath { get; set; }
        public string? FolderName { get; set; }
        public string? Keywords_ar { get; set; }
        public string? KeyWords_en { get; set; }
    }
}
