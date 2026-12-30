namespace companyZITS.Api.Dtos
{
    public class MenuPermsDTO
    {
        public int MenuId { get; set; }
        public Nullable<bool> Read { get; set; }
        public Nullable<bool> Insert { get; set; }
        public Nullable<bool> Update { get; set; }
        public Nullable<bool> Delete { get; set; }
    }
}
