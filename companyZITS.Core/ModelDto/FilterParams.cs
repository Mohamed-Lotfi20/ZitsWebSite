using System.ComponentModel.DataAnnotations;

namespace companyZITS.Core.ModelDto
{
    public class FilterParams
    {
        private const int MaxPageSize = 50;
        public int PageNumber { get; set; } = 1;

        private int pageSize = 50;

        public int PageSize
        {
            get { return pageSize; }
            set { pageSize = (value > MaxPageSize) ? MaxPageSize : value; }
        }
        public string? SearchValue { get; set; }

        [Required(ErrorMessage = "required")]
        public string SortField { get; set; }
        public string SortDirection { get; set; } = "ASC"; //DESC
    }
}
