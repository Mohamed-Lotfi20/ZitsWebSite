using System.ComponentModel.DataAnnotations;

namespace companyZITS.Core.SearchModels
{
    public class MenusOrderSM
    {
        public int? Id { get; set; }
        public Nullable<int> UserId { get; set; }
        public int MenuId { get; set; }

    }

    public class MenusOfUser
    {
        public int UserId { get; set; }


    }
}
