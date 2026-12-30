using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
   public  class ArticleFavoritesView
    {
        public int Id { get; set; }
        public Nullable<long> RowNo { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public int ArticleId { get; set; }
        public string ?PhotoURL { get; set; }
        public string? Title_Ar { get; set; }
        public string? Title_En { get; set; }
        public string? Discription_Ar { get; set; }
        public string? Discription_En { get; set; }
        public Nullable<System.DateTime> CreationDate { get; set; }
        public string Creator { get; set; }
    }
}
