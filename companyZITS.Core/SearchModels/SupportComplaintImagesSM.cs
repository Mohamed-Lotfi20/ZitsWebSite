using System.ComponentModel.DataAnnotations;

namespace companyZITS.Core.SearchModels
{
    public class SupportComplaintImagesSM
    {
        [Required]
        public int ComplaintId { get; set; }
    }
}
