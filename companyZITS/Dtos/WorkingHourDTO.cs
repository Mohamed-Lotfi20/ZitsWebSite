namespace companyZITS.Api.Dtos;

public class WorkingHourDTO
{
    public int Id { get; set; }
    public string Day_Ar { get; set; }
    public string Day_En { get; set; }
    public string FromHour { get; set; }
    public string ToHour { get; set; }
    public PhotoDTO? Photo { get; set; }

}

public class WorkingHourPutDTO
{
    public int Id { get; set; }
    public string Day_Ar { get; set; }
    public string Day_En { get; set; }
    public string FromHour { get; set; }
    public string ToHour { get; set; }

}

