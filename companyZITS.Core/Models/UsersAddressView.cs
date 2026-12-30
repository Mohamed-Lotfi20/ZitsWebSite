using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class UsersAddressView
    {
        public int Id { get; set; }
        public Nullable<long> RowNo { get; set; }
        public Nullable<int> UserId { get; set; }
        public string FullName { get; set; }
        public int GovernmentId { get; set; }
        public string GovenmentName_Ar { get; set; }
        public string GovenmentName_En { get; set; }
        public int CityId { get; set; }
        public string CityName_Ar { get; set; }
        public string CityName_En { get; set; }
        public string Address { get; set; }
    }
}
