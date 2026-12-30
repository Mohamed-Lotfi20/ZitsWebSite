using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class Category
    {
        public Category()
        {
            this.Products = new HashSet<Product>();
        }

        public int Id { get; set; }
        public string Name_Ar { get; set; }
        public string Name_EN { get; set; }
        public string? PhotoURL { get; set; }
        public string? PhotoTitle { get; set; }
        public string? PhotoDiscription { get; set; }
        public Nullable<bool> IsInTop5 { get; set; }
        public Nullable<System.DateTime> InsertedDate { get; set; }
        public int InsertedUserId { get; set; }
        public Nullable<int> LastModifiedUserId { get; set; }
        public Nullable<System.DateTime> LastModifiedDate { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
        [JsonIgnore]
        public virtual ICollection<Product> Products { get; set; }
        [JsonIgnore]
        public virtual User User { get; set; }

    }

}
