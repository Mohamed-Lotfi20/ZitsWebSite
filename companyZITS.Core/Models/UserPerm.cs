using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class UserPerm
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int MenuId { get; set; }

        public Nullable<bool> Read { get; set; }
        public Nullable<bool> Insert { get; set; }
        public Nullable<bool> Update { get; set; }
        public Nullable<bool> Delete { get; set; }
        
        [JsonIgnore]
        public virtual User User { get; set; }
    }
}
