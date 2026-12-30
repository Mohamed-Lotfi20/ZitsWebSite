using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class ArticleFavorite
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ArticleId { get; set; }
        public bool IsActive { get; set; }
        [JsonIgnore]
        public virtual Article Article { get; set; }
        [JsonIgnore]
        public virtual User User { get; set; }
    }
}
