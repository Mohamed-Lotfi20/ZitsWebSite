using System.ComponentModel.DataAnnotations;

namespace companyZITS.Api.Dtos
{
    public class ArticleDTO
    {
        public string Title_Ar { get; set; }
        public string Title_En { get; set; }
        public string Discription_Ar { get; set; }
        public string Discription_En { get; set; }
        public PhotoDTO? Photo { get; set; }

        public Nullable<bool> IsInTop { get; set; }
        public Nullable<bool> IsArabic { get; set; }

    }
    public class ArticlePutDTO
    {
        public int Id { get; set; }
        public string Title_Ar { get; set; }
        public string Title_En { get; set; }
        public string Discription_Ar { get; set; }
        public string Discription_En { get; set; }
        public Nullable<bool> IsInTop { get; set; }
        public Nullable<bool> IsArabic { get; set; }

    }

}
