namespace companyZITS.Api.Dtos
{
    public class UserPermsDTO
    {
        public int UserId { get; set; }
        public List<MenuPermsDTO> Perms { get; set; }
    }
}
