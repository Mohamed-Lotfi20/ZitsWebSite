using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.CSModels
{
    public class Customer
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public Nullable<int> ActivityId { get; set; }
        public Nullable<int> DistributorId { get; set; }
        public Nullable<int> AgentId { get; set; }
        public string? FieldName { get; set; }
        public System.DateTime RegDate { get; set; }
        public Nullable<System.DateTime> ActivationDate { get; set; }
        public Nullable<System.DateTime> ActiveToDate { get; set; }
        public string? Code { get; set; }
        public Nullable<int> ProgramId { get; set; }
        public string? Phone { get; set; }
        public string? BuildNo { get; set; }
        public string? Street { get; set; }
        public string? Area { get; set; }
        public string? Government { get; set; }
        public string? ImageUrl { get; set; }
        public Nullable<int> GovernmentId { get; set; }
        public Nullable<int> CityId { get; set; }
        public Nullable<int> VillageId { get; set; }
        public string? Address { get; set; }
        public string? KeySystem { get; set; }
        public Nullable<bool> IsDeleted { get; set; }

    }
}
